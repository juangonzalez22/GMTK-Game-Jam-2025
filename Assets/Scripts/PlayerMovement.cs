using System.Collections;
using Unity.Mathematics;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    private float horizontal;
    public float speed = 8f;
    public float jumpingPower = 16f;

    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;

    public LoopTest loopTest;
    private KeyCode pauseKey = KeyCode.Escape;

    public SpriteRenderer sprite;
    public GameObject SpriteObject;

    public UnityEngine.UI.Button nextLevelButton;
    public UnityEngine.UI.Button restartLevelButton;
    public UnityEngine.UI.Button homeButton;
    public UnityEngine.UI.Button home2Button;
    public UnityEngine.UI.Button reloadButton;

    private LoopTest.action currentAction;
    private LoopTest.action previousAction;

    public GameObject eyeOne;
    public GameObject eyeTwo;

    public GameObject DeathPanel;
    private int deathPanelYPositionFinal;

    public Transform eyeOneFront;
    public Transform eyeTwoFront;
    public Transform eyeOneJump;
    public Transform eyeTwoJump;
    public Transform eyeOneBack;
    public Transform eyeTwoBack;

    public float overlapSize = 0.5f;

    public Color frontColor = new Color(1f, 0f, 0f);
    public Color jumpColor = new Color(1f, 0f, 1f);
    public Color backColor = new Color(0f, 0f, 1f);

    public ParticleSystem movementParticle;
    public ParticleSystem fallParticle;
    public ParticleSystem deathParticle;

    public GameObject transitionMask;
    public float transitionDuration = 0.5f;

    [Range(0, 10)]
    public int occurAfterVelocity;
    [Range(0, 0.2f)]
    public float dustFormationPeriod;

    private float counter;
    private bool wasGrounded;

    public bool isAlive = true;
    public bool hasWon = false;
    public bool isPaused = false;

    public Transform startPosition;
    public Animator cinemachineAnimator;
    public GameObject exitDoor;

    public int deaths = 0;
    public TMP_Text deathCount;
    public GameObject winPanel;
    public TMP_Text winTextDeathCount;

    public SFX sfx;
    public GameObject startPanel;

    public AudioSource bgmSource;
    public float normalVolume = 0.5f;
    public float pauseVolume = 0.1f;
    public float normalPitch = 1f;
    public float pausePitch = 0.5f;

    public GameObject PausePanel;
    public GameObject finalPosition;

    [Header("Coyote Time")]
    [Tooltip("Tiempo en segundos para saltar tras salir del suelo")]
    public float coyoteTime = 0.2f;
    private float coyoteTimeCounter;

    // Helpers táctiles
    private bool TapDown() => Input.GetMouseButtonDown(0);
    private bool TapHeld() => Input.GetMouseButton(0);

    void Awake()
    {
        transform.position = startPosition.position;
        transform.rotation = startPosition.rotation;
        isAlive = false;
        rb.simulated = false;
        GetComponent<Collider2D>().enabled = false;
        deathParticle.Play();
        sprite.enabled = false;
        eyeOne.SetActive(false);
        eyeTwo.SetActive(false);
    }

    void Start()
    {
        deathPanelYPositionFinal = (int)DeathPanel.GetComponent<RectTransform>().localPosition.y;

        // Animación de entrada utilizando RectTransform
        RectTransform rt = startPanel.GetComponent<RectTransform>();
        LeanTween.moveY(rt, 0f, 0.5f)
            .setEase(LeanTweenType.easeInOutQuad)
            .setOnComplete(() =>
            {
                LeanTween.delayedCall(2f, () =>
                {
                    sfx.PlayTransitionInSound(100);
                    LeanTween.scale(transitionMask, Vector3.one * 30, transitionDuration)
                             .setEase(LeanTweenType.easeInOutQuad)
                             .setOnComplete(() =>
                             {
                                 // Subimos el panel de intro por RectTransform
                                 LeanTween.moveY(rt, 1200f, 0.5f)
                                          .setEase(LeanTweenType.easeInOutQuad)
                                          .setOnComplete(Respawn);
                             });
                });
            });

        currentAction = loopTest.currentAction;
        previousAction = currentAction;
        wasGrounded = IsGrounded();
        ApplyEyesAndColor(currentAction);
    }

    void Update()
    {
        if (Input.GetKeyDown(pauseKey) && isAlive && !hasWon)
            togglePause();

        deathCount.text = deaths >= 100 ? "!?" : deaths.ToString();
        winTextDeathCount.text = deathCount.text;

        counter += Time.deltaTime;
        if (!isAlive)
        {
            movementParticle?.Stop();
            return;
        }
        if (math.abs(rb.linearVelocity.x) > occurAfterVelocity && counter > dustFormationPeriod)
        {
            counter = 0f;
            if (IsGrounded()) movementParticle?.Play();
            else movementParticle?.Stop();
        }
        else if (rb.linearVelocity.x == 0f)
        {
            movementParticle?.Stop();
        }

        bool grounded = IsGrounded();
        if (!wasGrounded && grounded)
        {
            sfx.PlayGroundHitSound(100);
            fallParticle?.Play();
        }
        else if (!grounded)
        {
            fallParticle?.Stop();
        }
        wasGrounded = grounded;

        if (grounded) coyoteTimeCounter = coyoteTime;
        else coyoteTimeCounter -= Time.deltaTime;

        currentAction = loopTest.currentAction;

        if (currentAction == LoopTest.action.front && TapHeld() && isAlive && !hasWon && !isPaused)
            horizontal = 1f;
        else if (currentAction == LoopTest.action.back && TapHeld() && isAlive && !hasWon && !isPaused)
            horizontal = -1f;
        else
            horizontal = 0f;

        if ((currentAction == LoopTest.action.jump || currentAction == LoopTest.action.jump2)
            && TapDown()
            && coyoteTimeCounter > 0f
            && isAlive
            && !hasWon
            && !isPaused)
        {
            sfx.PlayJumpSound(50);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpingPower);
            coyoteTimeCounter = 0f;
        }

        if (currentAction != previousAction)
        {
            ApplyEyesAndColor(currentAction);
            previousAction = currentAction;
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(horizontal * speed, rb.linearVelocity.y);
    }

    private bool IsGrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.position, overlapSize, groundLayer);
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("MovingPlatform"))
            transform.SetParent(col.transform);
    }

    void OnCollisionExit2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("MovingPlatform"))
            Invoke(nameof(DetachFromPlatform), 0f);
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (!isAlive) return;
        if (col.CompareTag("Hazard")) Die();
        if (col.CompareTag("Exit")) levelComplete();
    }

    private void DetachFromPlatform() => transform.SetParent(null);

    public void togglePause()
    {
        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;
        bgmSource.pitch = isPaused ? pausePitch : normalPitch;
        bgmSource.volume = isPaused ? pauseVolume : normalVolume;
        PausePanel.SetActive(isPaused);
    }

    public void Die()
    {
        if (!isAlive) return;
        isAlive = false;
        sfx.PlayDeathSound(50);
        deaths++;
        cinemachineAnimator.SetTrigger("Shake");
        LeanTween.moveLocalY(DeathPanel, 0f, 0.5f).setEase(LeanTweenType.easeInOutQuad);
        rb.simulated = false;
        GetComponent<Collider2D>().enabled = false;
        deathParticle.Play();
        LeanTween.scale(SpriteObject, Vector3.zero, 0.1f)
                 .setEase(LeanTweenType.easeInOutQuad)
                 .setOnComplete(() => sprite.enabled = false);
        eyeOne.SetActive(false);
        eyeTwo.SetActive(false);
    }

    public void Respawn()
    {
        DisableButtons();
        LeanTween.moveLocalY(DeathPanel, deathPanelYPositionFinal, 0.5f).setEase(LeanTweenType.easeInOutQuad);
        transform.localScale = Vector3.zero;
        sprite.enabled = true;

        // **LIMPIA LA VELOCIDAD Y EL COYOTE-TIME**
        rb.linearVelocity = Vector2.zero;
        coyoteTimeCounter = 0f;
        // opcional: reinicia cualquier flag de salto
        horizontal = 0f;

        LeanTween.move(gameObject, startPosition.position, 0.5f)
                 .setEase(LeanTweenType.easeInOutQuad)
                 .setOnComplete(() =>
                 {
                     sfx.PlayRespawnSound(100);
                     LeanTween.scale(gameObject, Vector3.one, 0.5f)
                              .setEase(LeanTweenType.easeInOutQuad)
                              .setOnComplete(() =>
                              {
                                  eyeOne.SetActive(true);
                                  eyeTwo.SetActive(true);
                                  GetComponent<Collider2D>().enabled = true;

                                  // **AHORA** reactivas físicas y entrada
                                  isAlive = true;
                                  rb.simulated = true;
                                  EnableButtons();
                              });
                 });
    }


    private void levelComplete()
    {
        sfx.PlayVictorySound(100);
        LeanTween.moveLocalY(winPanel, 0, 0.5f).setEase(LeanTweenType.easeInOutQuad);
        rb.simulated = false;
        GetComponent<Collider2D>().enabled = false;
        LeanTween.move(gameObject, finalPosition.transform.position, 0.5f)
                 .setEase(LeanTweenType.easeInOutQuad)
                 .setOnComplete(() =>
                 {
                     LeanTween.scale(eyeOne, Vector3.zero, 0.5f)
                              .setEase(LeanTweenType.easeInOutQuad)
                              .setOnComplete(() => eyeOne.SetActive(false));
                     LeanTween.scale(eyeTwo, Vector3.zero, 0.5f)
                              .setEase(LeanTweenType.easeInOutQuad)
                              .setOnComplete(() => eyeTwo.SetActive(false));
                     LeanTween.scale(SpriteObject, Vector3.zero, 0.5f)
                              .setEase(LeanTweenType.easeInOutQuad)
                              .setOnComplete(() => SpriteObject.SetActive(false));
                 });
        hasWon = true;
    }

    public void restartLevel() => StartCoroutine(ReloadLevel());
    public void ReloadLevelFromPause() { if (isPaused) togglePause(); StartCoroutine(ReloadLevel()); }
    public void nextLevel(string name) => StartCoroutine(TransitionToNextLevel(name));
    public void mainMenuFromPause() { if (isPaused) togglePause(); StartCoroutine(GoToMainMenu()); }
    public void mainMenu() => StartCoroutine(GoToMainMenu());

    private IEnumerator TransitionToNextLevel(string scene)
    {
        DisableButtons();
        sfx.PlayTransitionInSound(100);
        LeanTween.scale(transitionMask, Vector3.zero, transitionDuration).setEase(LeanTweenType.easeInOutQuad);
        StartCoroutine(FadeOutBGM(transitionDuration));
        yield return new WaitForSeconds(transitionDuration + 0.5f);
        SceneManager.LoadScene(scene);
    }

    private IEnumerator ReloadLevel()
    {
        DisableButtons();
        sfx.PlayTransitionInSound(100);
        LeanTween.scale(transitionMask, Vector3.zero, transitionDuration).setEase(LeanTweenType.easeInOutQuad);
        StartCoroutine(FadeOutBGM(transitionDuration));
        yield return new WaitForSeconds(transitionDuration + 0.5f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private IEnumerator GoToMainMenu()
    {
        DisableButtons();
        sfx.PlayTransitionInSound(100);
        LeanTween.scale(transitionMask, Vector3.zero, transitionDuration).setEase(LeanTweenType.easeInOutQuad);
        StartCoroutine(FadeOutBGM(transitionDuration));
        yield return new WaitForSeconds(transitionDuration + 0.5f);
        SceneManager.LoadScene("MainMenu");
    }

    private IEnumerator FadeOutBGM(float dur)
    {
        float startVol = bgmSource.volume;
        LeanTween.value(gameObject, startVol, 0f, dur)
                 .setOnUpdate((float v) => bgmSource.volume = v);
        yield return new WaitForSeconds(dur);
    }

    private void DisableButtons()
    {
        nextLevelButton.interactable = false;
        restartLevelButton.interactable = false;
        homeButton.interactable = false;
        home2Button.interactable = false;
        reloadButton.interactable = false;
    }

    private void EnableButtons()
    {
        nextLevelButton.interactable = true;
        restartLevelButton.interactable = true;
        homeButton.interactable = true;
        home2Button.interactable = true;
        reloadButton.interactable = true;
    }

    private void ApplyEyesAndColor(LoopTest.action act)
    {
        float transitionTime = 0.2f;


        Color targetColor = frontColor;
        Vector3 targetPos1 = Vector3.zero;
        Vector3 targetPos2 = Vector3.zero;
        Vector3 targetScale1 = Vector3.one;
        Vector3 targetScale2 = Vector3.one;

        switch (act)
        {
            case LoopTest.action.front:
                targetColor = frontColor;
                targetPos1 = eyeOneFront.localPosition;
                targetPos2 = eyeTwoFront.localPosition;
                targetScale1 = eyeOneFront.localScale;
                targetScale2 = eyeTwoFront.localScale;
                break;

            case LoopTest.action.jump:
            case LoopTest.action.jump2:
                targetColor = jumpColor;
                targetPos1 = eyeOneJump.localPosition;
                targetPos2 = eyeTwoJump.localPosition;
                targetScale1 = eyeOneJump.localScale;
                targetScale2 = eyeTwoJump.localScale;
                break;

            case LoopTest.action.back:
                targetColor = backColor;
                targetPos1 = eyeOneBack.localPosition;
                targetPos2 = eyeTwoBack.localPosition;
                targetScale1 = eyeOneBack.localScale;
                targetScale2 = eyeTwoBack.localScale;
                break;
        }

        float t = transitionTime;

        // Transición de color del sprite
        LeanTween.color(sprite.gameObject, targetColor, t)
                 .setEase(LeanTweenType.easeInOutQuad);

        // Transiciones de posición
        LeanTween.moveLocal(eyeOne, targetPos1, t)
                 .setEase(LeanTweenType.easeInOutQuad);
        LeanTween.moveLocal(eyeTwo, targetPos2, t)
                 .setEase(LeanTweenType.easeInOutQuad);

        // Transiciones de escala
        LeanTween.scale(eyeOne, targetScale1, t)
                 .setEase(LeanTweenType.easeInOutQuad);
        LeanTween.scale(eyeTwo, targetScale2, t)
                 .setEase(LeanTweenType.easeInOutQuad);
    }

}
