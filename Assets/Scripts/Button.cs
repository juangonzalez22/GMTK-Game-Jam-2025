// Button.cs
using UnityEngine;

public class Button : MonoBehaviour
{
    [Header("Estado")]
    [Tooltip("Estado inicial del botón al iniciar la escena")]
    public bool startPressed = false;

    // Será actualizado en Start según startPressed
    private bool isPressed;

    [Header("Transición")]
    [Tooltip("Duración en segundos de las animaciones de color y escala")]
    public float transitionTime = 0.2f;

    [Header("Colores del Botón")]
    public Color buttonPressedColor;
    public Color buttonDefaultColor;

    [Header("Colores de los Bloques")]
    public Color blockPressedColor;
    public Color blockDefaultColor;

    [Header("Bloques Afectados")]
    public GameObject[] blocksAffected;

    [Header("Referencia (pública) al SpriteRenderer del Botón")]
    [Tooltip("Arrastra aquí el SpriteRenderer que pinta el botón, no el del collider u otro objeto")]
    public SpriteRenderer buttonRenderer;

    [Header("Partículas y Sonidos")]
    public ParticleSystem particles;
    public SFX sfx;

    [Header("Referencia al PlayerMovement")]
    public PlayerMovement playerMovement;

    // Estado anterior de vida del jugador
    private bool wasPlayerAlive;

    // Escalas fijas
    private const float SmallScale = 0.8f;
    private const float NormalScale = 1f;

    void Start()
    {
        // Inicializar estado según inspector
        isPressed = startPressed;

        // Aplicar valores iniciales con tween
        ApplyInitialVisuals();

        // Guardar el estado inicial de isAlive
        if (playerMovement != null)
            wasPlayerAlive = playerMovement.isAlive;

        // Validación de referencias
        if (buttonRenderer == null)
            Debug.LogError($"[{nameof(Button)}] No has asignado 'buttonRenderer' en el Inspector de {gameObject.name}.");
    }

    void Update()
    {
        if (playerMovement != null)
        {
            // Detectamos respawn: cambio de isAlive de false a true
            if (!wasPlayerAlive && playerMovement.isAlive)
                ResetToStartState();

            wasPlayerAlive = playerMovement.isAlive;
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        isPressed = !isPressed;
        UpdateButtonVisual();
        UpdateBlocksState();
    }

    /// <summary>
    /// Restaura estado al configurado en startPressed
    /// </summary>
    private void ResetToStartState()
    {
        isPressed = startPressed;
        ApplyInitialVisuals();
    }

    private void ApplyInitialVisuals()
    {
        // Botón: tween color inicial
        if (buttonRenderer != null)
        {
            LeanTween.color(buttonRenderer.gameObject,
                            isPressed ? buttonPressedColor : buttonDefaultColor,
                            transitionTime);
        }

        // Bloques: tween color, escala y ajuste de colisión inicial
        foreach (var block in blocksAffected)
        {
            if (block == null) continue;

            // Color destino
            Color targetColor = isPressed ? blockPressedColor : blockDefaultColor;
            LeanTween.color(block, targetColor, transitionTime);

            // Escala destino fija
            Vector3 targetScale = isPressed ? SmallScale * Vector3.one : NormalScale * Vector3.one;
            LeanTween.scale(block, targetScale, transitionTime)
                     .setEase(LeanTweenType.easeOutElastic);

            // Colisión
            var col = block.GetComponent<Collider2D>();
            if (col != null)
                col.enabled = !isPressed;
        }
    }

    private void UpdateButtonVisual()
    {
        if (buttonRenderer == null) return;

        particles?.Play();
        if (isPressed)
            sfx.PlayRepressedSound(100);
        else
            sfx.PlayUnpressedSound(100);

        // Tween color al presionar/soltar
        LeanTween.color(buttonRenderer.gameObject,
                        isPressed ? buttonPressedColor : buttonDefaultColor,
                        transitionTime);
    }

    private void UpdateBlocksState()
    {
        foreach (var block in blocksAffected)
        {
            if (block == null) continue;

            // Color destino
            Color targetColor = isPressed ? blockPressedColor : blockDefaultColor;
            LeanTween.color(block, targetColor, transitionTime);

            // Escala destino fija con tween
            Vector3 targetScale = isPressed ? SmallScale * Vector3.one : NormalScale * Vector3.one;
            LeanTween.scale(block, targetScale, transitionTime)
                     .setEase(LeanTweenType.easeOutElastic);

            // Colisión
            var col = block.GetComponent<Collider2D>();
            if (col != null)
                col.enabled = !isPressed;
        }
    }
}
