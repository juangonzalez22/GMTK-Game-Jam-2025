using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{

    public GameObject mask; // Referencia al objeto de la máscara
    public GameObject startButton; // Referencia al botón de inicio
    public GameObject levelSelectButton; // Referencia al botón de selección de nivel
    public GameObject aboutButton; // Referencia al botón de información
    public GameObject exitButton; // Referencia al botón de salir

    public int positionOffset = -100; // Desplazamiento de la posición del botón
    public Vector3 startButtonStartPosition; // Posición inicial del botón de inicio
    public Vector3 levelSelectButtonStartPosition; // Posición inicial del botón de selección de nivel
    public Vector3 aboutButtonStartPosition; // Posición inicial del botón de información
    public Vector3 exitButtonStartPosition; // Posición inicial del botón de salir





    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startButtonStartPosition = startButton.transform.localPosition;
        levelSelectButtonStartPosition = levelSelectButton.transform.localPosition;
        aboutButtonStartPosition = aboutButton.transform.localPosition;
        exitButtonStartPosition = exitButton.transform.localPosition;
        LeanTween.scale(mask, Vector3.one * 30, 0.5f)
                 .setEase(LeanTweenType.easeInOutQuad);
    }

    // Update is called once per frame
    void Update()
    {

    }

    // Al pasar por encima del botón de jugar
    public void OnPlayButtonHover()
    {
        LeanTween.moveLocalX(startButton, startButtonStartPosition.x + positionOffset, 0.2f)
                 .setEase(LeanTweenType.easeOutBack);
    }

    // Al salir del botón de jugar
    public void OnPlayButtonExit()
    {
        LeanTween.moveLocalX(startButton, startButtonStartPosition.x, 0.2f)
                 .setEase(LeanTweenType.easeInOutQuad);
    }

    // Al pasar por encima del botón de selección de nivel
    public void OnLevelSelectButtonHover()
    {
        LeanTween.moveLocalX(levelSelectButton, levelSelectButtonStartPosition.x + positionOffset, 0.2f)
                 .setEase(LeanTweenType.easeOutBack);
    }

    // Al salir del botón de selección de nivel
    public void OnLevelSelectButtonExit()
    {
        LeanTween.moveLocalX(levelSelectButton, levelSelectButtonStartPosition.x, 0.2f)
                 .setEase(LeanTweenType.easeInOutQuad);
    }

    // Al pasar por encima del botón de información
    public void OnAboutButtonHover()
    {
        LeanTween.moveLocalX(aboutButton, aboutButtonStartPosition.x + positionOffset, 0.2f)
                 .setEase(LeanTweenType.easeOutBack);
    }
    // Al salir del botón de información
    public void OnAboutButtonExit()
    {
        LeanTween.moveLocalX(aboutButton, aboutButtonStartPosition.x, 0.2f)
                 .setEase(LeanTweenType.easeInOutQuad);
    }
    // Al pasar por encima del botón de salir
    public void OnExitButtonHover()
    {
        LeanTween.moveLocalX(exitButton, exitButton.transform.localPosition.x + positionOffset, 0.2f)
                 .setEase(LeanTweenType.easeOutBack);
    }
    // Al salir del botón de salir
    public void OnExitButtonExit()
    {
        LeanTween.moveLocalX(exitButton, exitButtonStartPosition.x, 0.2f)
                 .setEase(LeanTweenType.easeInOutQuad);
    }

    public void startGameButton()
    {
        // Iniciar la transición al juego
        StartCoroutine(startGameCoroutine());
    }


    public void startGame()
    {
      
        
            SceneManager.LoadScene("GameIntro");
    
    }

    public IEnumerator exitGame()
    {
        // Iniciar la transición de salida
        LeanTween.scale(mask, Vector3.zero, 0.5f)
                 .setEase(LeanTweenType.easeInOutQuad);

        // Esperar un poco antes de salir
        yield return new WaitForSeconds(0.5f);

        // Salir del juego
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // Para detener la reproducción en el editor
#endif
    }

    public void exitGameButton()
    {
        // Iniciar la transición de salida
        StartCoroutine(exitGame());
    }

    public IEnumerator startGameCoroutine()
    {

        //Obtener todos los botones y desactivarlos
        startButton.GetComponent<UnityEngine.UI.Button>().interactable = false;
        levelSelectButton.GetComponent<UnityEngine.UI.Button>().interactable = false;
        aboutButton.GetComponent<UnityEngine.UI.Button>().interactable = false;
        // Animar la máscara para que se desvanezca
        LeanTween.scale(mask, Vector3.zero, 0.5f)
                 .setEase(LeanTweenType.easeInOutQuad);

        // Esperar a que la animación termine
        yield return new WaitForSeconds(0.5f);

        // Cargar la escena del juego
        startGame();


    }

    public void levelSelectButtonPressed()
    {
        // Iniciar la transición a la selección de nivel
        StartCoroutine(goToLevelSelect());
    }

    public void mainMenuButtonPressed()
    {
        // Iniciar la transición al menú de información
        StartCoroutine(goToMainMenu());
    }

    public void aboutButtonPressed()
    {
        // Iniciar la transición a la escena de información
        StartCoroutine(goToAbout());
    }

    public IEnumerator goToLevelSelect()
    {
        foreach (var button in FindObjectsByType<UnityEngine.UI.Button>(FindObjectsSortMode.None))
        {
            button.interactable = false;
        }

        //Obtener todos los botones y desactivarlos
        startButton.GetComponent<UnityEngine.UI.Button>().interactable = false;
        levelSelectButton.GetComponent<UnityEngine.UI.Button>().interactable = false;
        aboutButton.GetComponent<UnityEngine.UI.Button>().interactable = false;
        // Animar la máscara para que se desvanezca
        LeanTween.scale(mask, Vector3.zero, 0.5f)
                 .setEase(LeanTweenType.easeInOutQuad);

        // Esperar un poco antes de cargar la escena de selección de nivel
        yield return new WaitForSeconds(0.5f);

        // Cargar la escena de selección de nivel
        SceneManager.LoadScene("LevelSelect");
    }

    public IEnumerator goToAbout()
    {

        foreach (var button in FindObjectsByType<UnityEngine.UI.Button>(FindObjectsSortMode.None))
        {
            button.interactable = false;
        }
        //Obtener todos los botones y desactivarlos
        startButton.GetComponent<UnityEngine.UI.Button>().interactable = false;
        levelSelectButton.GetComponent<UnityEngine.UI.Button>().interactable = false;
        aboutButton.GetComponent<UnityEngine.UI.Button>().interactable = false;
        // Animar la máscara para que se desvanezca
        LeanTween.scale(mask, Vector3.zero, 0.5f)
                 .setEase(LeanTweenType.easeInOutQuad);

        // Esperar un poco antes de cargar la escena de información
        yield return new WaitForSeconds(0.5f);

        // Cargar la escena de información
        SceneManager.LoadScene("About");
    }

    public IEnumerator goToMainMenu()
    {

        foreach (var button in FindObjectsByType<UnityEngine.UI.Button>(FindObjectsSortMode.None))
        {
            button.interactable = false;
        }
        //Obtener todos los botones y desactivarlos
        startButton.GetComponent<UnityEngine.UI.Button>().interactable = false;
        levelSelectButton.GetComponent<UnityEngine.UI.Button>().interactable = false;
        aboutButton.GetComponent<UnityEngine.UI.Button>().interactable = false;
        // Animar la máscara para que se desvanezca
        LeanTween.scale(mask, Vector3.zero, 0.5f)
                 .setEase(LeanTweenType.easeInOutQuad);

        // Esperar un poco antes de cargar la escena del menú principal
        yield return new WaitForSeconds(0.5f);

        // Cargar la escena del menú principal
        SceneManager.LoadScene("MainMenu");
    }

    public IEnumerator goToLevel(string levelName)
    {
        foreach (var button in FindObjectsByType<UnityEngine.UI.Button>(FindObjectsSortMode.None))
        {
            button.interactable = false;
        }

        //Obtener todos los botones y desactivarlos
        startButton.GetComponent<UnityEngine.UI.Button>().interactable = false;
        levelSelectButton.GetComponent<UnityEngine.UI.Button>().interactable = false;
        aboutButton.GetComponent<UnityEngine.UI.Button>().interactable = false;
        // Animar la máscara para que se desvanezca
        LeanTween.scale(mask, Vector3.zero, 0.5f)
                 .setEase(LeanTweenType.easeInOutQuad);



        // Iniciar la transición al nivel seleccionado
        StartCoroutine(startGameCoroutine());

        // Esperar un poco antes de cargar el nivel
        yield return new WaitForSeconds(0.5f);

        // Cargar la escena del nivel seleccionado
        SceneManager.LoadScene(levelName);
    }

    public void goToLevelButton(string levelName)
    {
        // Iniciar la transición al juego
        StartCoroutine(goToLevel(levelName));
    }


}
