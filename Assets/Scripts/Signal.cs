using UnityEngine;
using TMPro;

public class Signal : MonoBehaviour
{
    public GameObject panel;
    public float timeToGoDown = 1f;
    public float timeToGoUp = 1f;
    public TMP_Text textField;

    public int downPosition = 540;
    public int upPosition = 850;

    public string[] texts;
    private int textIndex = 0;

    public SFX sfx;

    public WobblyText wobblyText;

    [System.Serializable]
    public struct WobblyTextData
    {
        public float waveSpeed;
        public float spatialFrequency;
        public float amplitude;
    }

    public WobblyTextData[] wobblyTextDataArray;

    void Start()
    {
        // Primer texto
        textField.text = texts[textIndex];
        // Asegurarnos de que wobblyText no sea null
        if (wobblyText == null)
            wobblyText = GetComponent<WobblyText>();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
            return;

        textField.text = texts[textIndex];

        // Aplicar datos de WobblyText si existe
        if (wobblyText != null && wobblyTextDataArray != null && textIndex < wobblyTextDataArray.Length)
        {
            var data = wobblyTextDataArray[textIndex];
            wobblyText.waveSpeed        = data.waveSpeed;
            wobblyText.spatialFrequency = data.spatialFrequency;
            wobblyText.amplitude        = data.amplitude;
        }

        // Solo cancelar/animar si panel sigue vivo
        if (panel != null)
        {
            LeanTween.cancel(panel);
            LeanTween.moveLocalY(panel, downPosition, timeToGoDown)
                     .setEase(LeanTweenType.easeOutExpo);
            // Reproducir sonido de deslizamiento de texto
            if (sfx != null)
            {
                sfx.PlayTextSlideSound(100); // Asumiendo volumen 100 como máximo
            }
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
            return;

        // Avanzar índice sin pasarse del array
        textIndex = Mathf.Min(textIndex + 1, texts.Length - 1);

        // Animar subida solo si panel existe
        if (panel != null)
        {
            LeanTween.cancel(panel);
            LeanTween.moveLocalY(panel, upPosition, timeToGoUp)
                     .setEase(LeanTweenType.easeOutExpo);
            // Reproducir sonido de deslizamiento de texto
            if (sfx != null)
            {
                sfx.PlayTextSlideSound(100); // Asumiendo volumen 100 como máximo
            }
        }
    }
}
