using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class IntroManager : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text consoleText;
    public TMP_Text nameText;
    public TMP_Text dialogueText;
    public TMP_Text startTyping;             // Nuevo TMP para el prompt de inicio

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip clipKeyPress;     // Sonido al pulsar cualquier tecla
    public AudioClip clipLineChange;   // Sonido al finalizar línea de consola
    public AudioClip clipEzra;         // Sonido cuando habla Ezra
    public AudioClip clipTravis;       // Sonido cuando habla Travis

    [Header("Typing Settings")]
    public float delayBetweenKeys = 0.04f;

    [Header("Prompt Settings")]
    public float promptDelay = 5f;          // Segundos antes de mostrar prompt
    public float promptFadeTime = 1f;       // Tiempo de fade-in
    public float promptMaxAlpha = 1f;       // Alpha máximo del fade-in

    [Header("Skip Settings")]
    public float holdToSkipTime = 3f;       // Segundos de mantener presionado para saltar

    private Queue<IEnumerator> introQueue = new Queue<IEnumerator>();
    private string printedText = "";
    private string currentLine = "";
    private int currentCharIndex = 0;
    private bool waitingForKey = false;
    private bool hasStartedTyping = false;

    private float holdTimer = 0f;
    private bool isHolding = false;

    public int hasSeenIntro = 0;

    void Start()
    {
        consoleText.text = "";
        nameText.text = "";
        dialogueText.text = "";
        if (startTyping != null)
            startTyping.gameObject.SetActive(false);

        // Encolamos la secuencia
        introQueue.Enqueue(TypeByKey("> INITIALIZING SYSTEM -"));
        introQueue.Enqueue(TypeByKey("> LOADING automaton prototype -"));
        introQueue.Enqueue(CallExternalRoutine(empty()));
        introQueue.Enqueue(CallExternalRoutine(dialogue1()));
        introQueue.Enqueue(TypeByKey("> PATCHING movement logic -"));
        introQueue.Enqueue(TypeByKey("> SYSTEM STATUS : Vaguely operational -"));
        introQueue.Enqueue(TypeByKey("> STABILITY LEVEL : 12% -"));
        introQueue.Enqueue(CallExternalRoutine(empty()));
        introQueue.Enqueue(CallExternalRoutine(dialogue2()));
        introQueue.Enqueue(TypeByKey("> NAME ENTER : R.U.L.U -"));
        introQueue.Enqueue(CallExternalRoutine(empty()));
        introQueue.Enqueue(CallExternalRoutine(dialogue3()));
        introQueue.Enqueue(TypeByKey("> ENTERING final test -"));
        introQueue.Enqueue(TypeByKey("> ESTIMATED GRADE : 2/10 -"));
        introQueue.Enqueue(CallExternalRoutine(empty()));
        introQueue.Enqueue(CallExternalRoutine(dialogue4()));
        introQueue.Enqueue(TypeByKey("> INPUT AMOUNT : SPACEBAR -"));
        introQueue.Enqueue(TypeByKey("> INPUT BUTTON : SPACEBAR -"));
        introQueue.Enqueue(CallExternalRoutine(empty()));
        introQueue.Enqueue(CallExternalRoutine(dialogue5()));
        introQueue.Enqueue(TypeByKey("> WELCOME TO R.U.L.U -"));
        introQueue.Enqueue(ShowDots());
        introQueue.Enqueue(CallExternalRoutine(empty()));
        introQueue.Enqueue(CallExternalRoutine(startGame()));

        StartCoroutine(RunIntro());
        StartCoroutine(PromptStartTyping());
    }

    void Update()
    {
        // Detectar hold para skip
        if (Input.GetMouseButton(0))
        {
            if (!isHolding)
            {
                isHolding = true;
                holdTimer = 0f;
            }
            else
            {
                holdTimer += Time.deltaTime;
                if (holdTimer >= holdToSkipTime)
                {
                    SkipIntro();
                    return;
                }
            }
        }
        else
        {
            isHolding = false;
            holdTimer = 0f;
        }

        // Detectar back button en Android o ESC
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SkipIntro();
            return;
        }

        if (!hasStartedTyping && Input.anyKeyDown)
        {
            hasStartedTyping = true;
            if (startTyping != null)
            {
                LeanTween.cancel(startTyping.gameObject);
                startTyping.gameObject.SetActive(false);
            }
        }

        if (waitingForKey && Input.anyKeyDown)
        {
            audioSource.PlayOneShot(clipKeyPress);
            currentCharIndex++;
            UpdateConsoleText();
        }
    }

    private void SkipIntro()
    {
        StopAllCoroutines();
        StartCoroutine(startGame());
    }

    IEnumerator RunIntro()
    {
        while (introQueue.Count > 0)
            yield return StartCoroutine(introQueue.Dequeue());
    }

    IEnumerator PromptStartTyping()
    {
        yield return new WaitForSeconds(promptDelay);
        if (!hasStartedTyping && startTyping != null)
            ShowStartTyping();
    }

    void ShowStartTyping()
    {
        startTyping.gameObject.SetActive(true);
        Color c = startTyping.color; c.a = 0f; startTyping.color = c;

        LeanTween.value(startTyping.gameObject, 0f, promptMaxAlpha, promptFadeTime)
                 .setOnUpdate((float val) =>
                 {
                     Color col = startTyping.color; col.a = val; startTyping.color = col;
                 });
    }

    IEnumerator TypeByKey(string text)
    {
        currentLine = text;
        currentCharIndex = 0;
        waitingForKey = true;

        while (currentCharIndex < currentLine.Length)
            yield return null;

        audioSource.PlayOneShot(clipLineChange);
        printedText += currentLine + "\n";
        waitingForKey = false;
    }

    IEnumerator empty()
    {
        printedText = "";
        currentLine = "";
        currentCharIndex = 0;
        waitingForKey = false;
        consoleText.text = "";
        nameText.text = "";
        dialogueText.text = "";
        UpdateConsoleText();
        yield return null;
    }

    IEnumerator startGame()
    {
        PlayerPrefs.SetInt("hasSeenIntro", 1);
        PlayerPrefs.Save();
        yield return new WaitForSeconds(0.2f);
        SceneManager.LoadScene("1 Level");
    }

    IEnumerator dialogue1()
    {
        audioSource.PlayOneShot(clipEzra);
        nameText.text = "EZRA";
        dialogueText.text = "Are you sure this is going to work?";
        yield return new WaitForSeconds(3f);

        audioSource.PlayOneShot(clipTravis);
        nameText.text = "TRAVIS";
        dialogueText.text = "Of course it will! I have everything under control.";
        yield return new WaitForSeconds(3f);

        audioSource.PlayOneShot(clipEzra);
        nameText.text = "EZRA";
        dialogueText.text = "Dude. It's a project from a week ago and...";
        yield return new WaitForSeconds(2f);

        audioSource.PlayOneShot(clipTravis);
        nameText.text = "TRAVIS";
        dialogueText.text = "Yes. We did it in 2 hours.";
        yield return new WaitForSeconds(2f);

        nameText.text = "";
        dialogueText.text = "";
    }

    IEnumerator dialogue2()
    {
        audioSource.PlayOneShot(clipEzra);
        nameText.text = "EZRA";
        dialogueText.text = "Let me see the name";
        yield return new WaitForSeconds(3f);

        audioSource.PlayOneShot(clipTravis);
        nameText.text = "TRAVIS";
        dialogueText.text = "Here it is";
        yield return new WaitForSeconds(2f);

        nameText.text = "";
        dialogueText.text = "";
    }

    IEnumerator dialogue3()
    {
        audioSource.PlayOneShot(clipEzra);
        nameText.text = "EZRA";
        dialogueText.text = "What the hell does R.U.L.U mean?";
        yield return new WaitForSeconds(3f);

        audioSource.PlayOneShot(clipTravis);
        nameText.text = "TRAVIS";
        dialogueText.text = "Oh. It is the cycle. Right, Up, Left, Up. It is a movement pattern.";
        yield return new WaitForSeconds(4f);

        audioSource.PlayOneShot(clipEzra);
        nameText.text = "EZRA";
        dialogueText.text = "That name sucks.";
        yield return new WaitForSeconds(2f);

        audioSource.PlayOneShot(clipTravis);
        nameText.text = "TRAVIS";
        dialogueText.text = "I know.";
        yield return new WaitForSeconds(2f);

        nameText.text = "";
        dialogueText.text = "";
    }

    IEnumerator dialogue4()
    {
        audioSource.PlayOneShot(clipEzra);
        nameText.text = "EZRA";
        dialogueText.text = "We are going to fail this test, you know?";
        yield return new WaitForSeconds(3f);

        audioSource.PlayOneShot(clipTravis);
        nameText.text = "TRAVIS";
        dialogueText.text = "Only if you keep doubting me.";
        yield return new WaitForSeconds(3f);

        nameText.text = "";
        dialogueText.text = "";
    }

    IEnumerator dialogue5()
    {
        audioSource.PlayOneShot(clipEzra);
        nameText.text = "EZRA";
        dialogueText.text = "This is going to explode.";
        yield return new WaitForSeconds(3f);

        audioSource.PlayOneShot(clipTravis);
        nameText.text = "TRAVIS";
        dialogueText.text = "Maybe. But it is going to be fun.";
        yield return new WaitForSeconds(3f);

        nameText.text = "";
        dialogueText.text = "";
    }

    IEnumerator CallExternalRoutine(IEnumerator routine)
    {
        yield return StartCoroutine(routine);
    }

    IEnumerator ShowDots()
    {
        for (int i = 0; i < 3; i++)
        {
            printedText += ".";
            consoleText.text = printedText;
            yield return new WaitForSeconds(0.4f);
        }
        printedText += "\n";
    }

    void UpdateConsoleText()
    {
        consoleText.text = printedText +
            currentLine.Substring(0, Mathf.Clamp(currentCharIndex, 0, currentLine.Length));
    }
}
