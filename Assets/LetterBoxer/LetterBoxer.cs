using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LetterBoxer : MonoBehaviour
{
    public enum ReferenceMode { DesignedAspectRatio, OrginalResolution };

    public Color matteColor = new Color(0, 0, 0, 1);
    public ReferenceMode referenceMode;
    public float x = 16;
    public float y = 9;
    public float width = 960;
    public float height = 540;
    public bool onAwake = true;
    public bool checkResolutionChange = true;

    private Camera cam;
    private Camera letterBoxerCamera;

    private int lastScreenWidth;
    private int lastScreenHeight;

    private void Awake()
    {
        cam = GetComponent<Camera>();
        AddLetterBoxingCamera();

        if (onAwake)
        {
            PerformSizing();
        }

        // Guarda la resolución inicial
        lastScreenWidth = Screen.width;
        lastScreenHeight = Screen.height;
    }

    private void Update()
    {
        if (checkResolutionChange)
        {
            if (Screen.width != lastScreenWidth || Screen.height != lastScreenHeight)
            {
                PerformSizing();
                lastScreenWidth = Screen.width;
                lastScreenHeight = Screen.height;
            }
        }
    }

    private void OnValidate()
    {
        x = Mathf.Max(1, x);
        y = Mathf.Max(1, y);
        width = Mathf.Max(1, width);
        height = Mathf.Max(1, height);
    }

    private void AddLetterBoxingCamera()
    {
        Camera[] allCameras = FindObjectsByType<Camera>(FindObjectsSortMode.None);
        foreach (Camera camera in allCameras)
        {
            if (camera.depth == -100)
            {
                Debug.LogError("Found " + camera.name + " with a depth of -100. Will cause letter boxing issues. Please increase its depth.");
            }
        }

        letterBoxerCamera = new GameObject("Letter Boxer Camera").AddComponent<Camera>();
        letterBoxerCamera.backgroundColor = matteColor;
        letterBoxerCamera.cullingMask = 0;
        letterBoxerCamera.depth = -100;
        letterBoxerCamera.farClipPlane = 1;
        letterBoxerCamera.useOcclusionCulling = false;
        letterBoxerCamera.allowHDR = false;
        letterBoxerCamera.allowMSAA = false;
        letterBoxerCamera.clearFlags = CameraClearFlags.Color;
    }

    private void PerformSizing()
    {
        float targetRatio = x / y;

        if (referenceMode == ReferenceMode.OrginalResolution)
        {
            targetRatio = width / height;
        }

        float windowAspect = (float)Screen.width / Screen.height;
        float scaleHeight = windowAspect / targetRatio;

        if (scaleHeight < 1.0f) // Letterbox (horizontal bars)
        {
            cam.rect = new Rect(0, (1.0f - scaleHeight) / 2.0f, 1.0f, scaleHeight);
        }
        else // Pillarbox (vertical bars)
        {
            float scaleWidth = 1.0f / scaleHeight;
            cam.rect = new Rect((1.0f - scaleWidth) / 2.0f, 0, scaleWidth, 1.0f);
        }
    }
}
