using System;
using UnityEngine;

public class LoopTest : MonoBehaviour
{
    public enum action
    {
        front,
        jump,
        back,
        jump2
    }

    [Header("Estado")]
    public action currentAction;
    private action lastAction;

    [Header("Referencias")]
    public SFX sfx;
    public PlayerMovement playerMovement;
    public GameObject indicatorSquare;

    [Header("Escalados")]
    public Vector3 pressedScale = new Vector3(0.9f, 0.9f, 1f);
    private Vector3 originalScale;

    [Header("Colores")]
    public Color frontColor = new Color(1f, 0f, 0f);   // Rojo
    public Color jumpColor  = new Color(1f, 0f, 1f);    // Magenta
    public Color backColor  = new Color(0f, 0f, 1f);    // Azul

    [Header("Ángulos")]
    public float frontAngle =   0f;
    public float jumpAngle  =  90f;
    public float backAngle  = 180f;

    [Header("Timing")]
    public float transitionTime = 0.25f;

    // Banderas de control
    private bool isPlayerAlive;
    private bool hasWon;
    private bool isPaused;

    void Start()
    {
        originalScale = indicatorSquare.transform.localScale;
        lastAction    = currentAction;
        ApplyActionVisuals(currentAction);
    }

    void Update()
    {
        // Actualizar banderas
        isPlayerAlive = playerMovement.isAlive;
        hasWon        = playerMovement.hasWon;
        isPaused      = playerMovement.isPaused;

        // Si no está vivo o ganó, solo mostramos la animación estática
        if (!isPlayerAlive || hasWon)
        {
            LeanTween.scale(indicatorSquare, originalScale, 0.15f)
                     .setEase(LeanTweenType.easeInOutQuad);

            // Color/rotación segun currentAction
            switch (currentAction)
            {
                case action.front:
                    LeanTween.color(indicatorSquare, frontColor, transitionTime)
                             .setEase(LeanTweenType.easeOutExpo);
                    LeanTween.rotateZ(indicatorSquare, frontAngle, transitionTime)
                             .setEase(LeanTweenType.easeOutExpo);
                    break;

                case action.jump:
                case action.jump2:
                    LeanTween.color(indicatorSquare, jumpColor, transitionTime)
                             .setEase(LeanTweenType.easeOutExpo);
                    LeanTween.rotateZ(indicatorSquare, jumpAngle, transitionTime)
                             .setEase(LeanTweenType.easeOutExpo);
                    break;

                case action.back:
                    LeanTween.color(indicatorSquare, backColor, transitionTime)
                             .setEase(LeanTweenType.easeOutExpo);
                    LeanTween.rotateZ(indicatorSquare, backAngle, transitionTime)
                             .setEase(LeanTweenType.easeOutExpo);
                    break;
            }

            return;
        }

        // Detectar tap inicial
        if (Input.GetMouseButtonDown(0) && !hasWon && !isPaused)
        {
            LeanTween.cancel(indicatorSquare);
            LeanTween.scale(indicatorSquare, pressedScale, 0.15f)
                     .setEase(LeanTweenType.easeInOutQuad);
            sfx.PlayPressLoop(50);
        }

        // Detectar fin de tap y avanzar acción
        if (Input.GetMouseButtonUp(0) && !hasWon && !isPaused)
        {
            LeanTween.cancel(indicatorSquare);
            LeanTween.scale(indicatorSquare, originalScale, 0.15f)
                     .setEase(LeanTweenType.easeInOutQuad);

            int count = Enum.GetValues(typeof(action)).Length;
            currentAction = (action)(((int)currentAction + 1) % count);
            sfx.PlayReleaseLoop(50);
        }

        // Si cambió la acción, actualizar visuales
        if (currentAction != lastAction)
        {
            ApplyActionVisuals(currentAction);
            lastAction = currentAction;
        }
    }

    private void ApplyActionVisuals(action act)
    {
        Color  targetColor;
        float  targetRotation;

        switch (act)
        {
            case action.front:
                targetColor    = frontColor;
                targetRotation = frontAngle;
                break;

            case action.jump:
            case action.jump2:
                targetColor    = jumpColor;
                targetRotation = jumpAngle;
                break;

            case action.back:
                targetColor    = backColor;
                targetRotation = backAngle;
                break;

            default:
                targetColor    = Color.white;
                targetRotation = 0f;
                break;
        }

        LeanTween.color(indicatorSquare, targetColor, transitionTime)
                 .setEase(LeanTweenType.easeOutExpo);
        LeanTween.rotateZ(indicatorSquare, targetRotation, transitionTime)
                 .setEase(LeanTweenType.easeOutExpo);
    }
}
