using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class MenuIntro : MonoBehaviour
{
    public GameObject arrow;
    public int rightRotation = -45;
    public int leftRotation = 45;
    public int upRotation = 0;

    public TMP_Text R;
    public TMP_Text U1;
    public TMP_Text L;
    public TMP_Text U2;

    public float letterIncrease = 1.5f;

    public float beatDuration = 0.5f;

    public GameObject mask;

    public Color rightColor = new Color(1f, 0f, 0f);   // Rojo
    public Color UpColor = new Color(1f, 0f, 1f);    // Magenta
    public Color leftColor = new Color(0f, 0f, 1f);    // Azul
    public Color neutralColor = new Color(1f, 1f, 1f); // Blanco




    public GameObject startObject;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(transitionMask());
        StartCoroutine(rotateArrow());
        StartCoroutine(sizeLetters());
        StartCoroutine(startObjectIntro());
    }

    // Update is called once per frame
    void Update()
    {
        // Si se presiona cualquier tecla, se inicia la transición al menú principal
        if (Input.anyKeyDown)
        {
            OnStartButtonPressed();
        }
    }

    public IEnumerator ArrowIntro()
    {
        LeanTween.rotateZ(arrow, rightRotation, 0.2f)
                 .setEase(LeanTweenType.easeOutBack);
        yield return new WaitForSeconds(beatDuration);
        LeanTween.rotateZ(arrow, upRotation, 0.2f)
                 .setEase(LeanTweenType.easeOutBack);
        yield return new WaitForSeconds(beatDuration);
        LeanTween.rotateZ(arrow, leftRotation, 0.2f)
                 .setEase(LeanTweenType.easeOutBack);
        yield return new WaitForSeconds(beatDuration);
        LeanTween.rotateZ(arrow, upRotation, 0.2f)
                 .setEase(LeanTweenType.easeOutBack);
        yield return new WaitForSeconds(beatDuration);
    }

    public IEnumerator transitionMask()
    {
        yield return new WaitForSeconds(beatDuration * 4);
        LeanTween.scale(mask, Vector3.one * 25, 1f)
                 .setEase(LeanTweenType.easeInOutQuad);
    }

    public IEnumerator LetterIntro()
    {
        // Animar letras
        LeanTween.scale(U2.gameObject, Vector3.one, 0.2f)
                 .setEase(LeanTweenType.easeOutBack);
        LeanTween.scale(R.gameObject, Vector3.one * letterIncrease, 0.2f)
                 .setEase(LeanTweenType.easeOutBack);

        // Colorear la letra R de rojo con LeanTween, y la U2 de blanco
        LeanTween.value(R.gameObject, c => R.color = c, R.color, rightColor, 0.2f)
                 .setEase(LeanTweenType.easeOutBack);
        LeanTween.value(U2.gameObject, c => U2.color = c, U2.color, neutralColor, 0.2f)
                 .setEase(LeanTweenType.easeOutBack);

        yield return new WaitForSeconds(beatDuration);


        // Animar letras
        LeanTween.scale(R.gameObject, Vector3.one, 0.2f)
                 .setEase(LeanTweenType.easeOutBack);
        LeanTween.scale(U1.gameObject, Vector3.one * letterIncrease, 0.2f)
                 .setEase(LeanTweenType.easeOutBack);

        // Colorear la letra U1 de magenta, y la R de blanco
        LeanTween.value(U1.gameObject, c => U1.color = c, U1.color, UpColor, 0.2f)
                 .setEase(LeanTweenType.easeOutBack);
        LeanTween.value(R.gameObject, c => R.color = c, R.color, neutralColor, 0.2f)
                 .setEase(LeanTweenType.easeOutBack);

        yield return new WaitForSeconds(beatDuration);


        // Animar letras
        LeanTween.scale(U1.gameObject, Vector3.one, 0.2f)
                 .setEase(LeanTweenType.easeOutBack);
        LeanTween.scale(L.gameObject, Vector3.one * letterIncrease, 0.2f)
                    .setEase(LeanTweenType.easeOutBack);


        // Colorear la letra L de azul, y la U1 de blanco
        LeanTween.value(L.gameObject, c => L.color = c, L.color, leftColor, 0.2f)
                 .setEase(LeanTweenType.easeOutBack);
        LeanTween.value(U1.gameObject, c => U1.color = c, U1.color, neutralColor, 0.2f)
                    .setEase(LeanTweenType.easeOutBack);


        yield return new WaitForSeconds(beatDuration);
        // Animar letras
        LeanTween.scale(L.gameObject, Vector3.one, 0.2f)
                 .setEase(LeanTweenType.easeOutBack);
        LeanTween.scale(U2.gameObject, Vector3.one * letterIncrease, 0.2f)
                 .setEase(LeanTweenType.easeOutBack);

        // Colorear la letra U2 de magenta, y la L de blanco
        LeanTween.value(U2.gameObject, c => U2.color = c, U2.color, UpColor, 0.2f)
                 .setEase(LeanTweenType.easeOutBack);

        LeanTween.value(L.gameObject, c => L.color = c, L.color, neutralColor, 0.2f)
                 .setEase(LeanTweenType.easeOutBack);


        yield return new WaitForSeconds(beatDuration);
    }

    public IEnumerator startObjectAnimation()
    {
        startObject.SetActive(true);
        yield return new WaitForSeconds(beatDuration * 2);
        startObject.SetActive(false);
        yield return new WaitForSeconds(beatDuration * 2);
    }

    IEnumerator startObjectIntro()
    {
        while (true)
        {
            yield return StartCoroutine(startObjectAnimation());
        }
    }

    public IEnumerator FadeOutBGM(float duration)
    {
        AudioSource source = GetComponent<AudioSource>();

        if (source == null)
        {
            Debug.LogWarning("No AudioSource found on this GameObject.");
            yield break;
        }

        LeanTween.value(gameObject, source.volume, 0f, duration)
            .setOnUpdate((float val) =>
            {
                source.volume = val;
            });

        yield return new WaitForSeconds(duration);
    }




    IEnumerator rotateArrow()
    {
        while (true)
        {
            yield return StartCoroutine(ArrowIntro());

        }
    }

    IEnumerator sizeLetters()
    {
        while (true)
        {
            yield return StartCoroutine(LetterIntro());
        }

    }

    IEnumerator goToMainMenu()
    {
        LeanTween.scale(mask, Vector3.zero, 1f)
                 .setEase(LeanTweenType.easeInOutQuad);
        yield return StartCoroutine(FadeOutBGM(1f));
        yield return new WaitForSeconds(1f);
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");

    }
    
    public void OnStartButtonPressed()
    {
        StartCoroutine(goToMainMenu());
    }



}
