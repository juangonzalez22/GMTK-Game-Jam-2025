using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class WobblyText : MonoBehaviour
{
    [Header("Referencias")]
    [Tooltip("El componente TextMeshPro a animar")]
    public TMP_Text textComponent;

    [Header("Parámetros de onda")]
    [Tooltip("Velocidad a la que avanza la onda")]
    [SerializeField] public float waveSpeed = 2f;
    [Tooltip("Frecuencia espacial (desfase por posición X)")]
    [SerializeField] public float spatialFrequency = 0.01f;
    [Tooltip("Amplitud vertical de la onda")]
    [SerializeField] public float amplitude = 10f;

    
}
