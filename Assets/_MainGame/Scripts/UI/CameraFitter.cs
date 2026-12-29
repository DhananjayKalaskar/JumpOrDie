using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFitter : MonoBehaviour
{
    [SerializeField] private float targetGridWidth = 7.5f;
    [SerializeField] private float minOrthoSize = 5.5f;

    private int lastW, lastH;

    private void Start() => Fit();
    private void Update()
    {
        // Browser window resize hone par auto-adjust
        if (Screen.width != lastW || Screen.height != lastH) Fit();
    }

    private void Fit()
    {
        lastW = Screen.width;
        lastH = Screen.height;
        float aspect = (float)Screen.width / Mathf.Max(1, Screen.height);
        Camera.main.orthographicSize = Mathf.Max(minOrthoSize, targetGridWidth / (2f * aspect));
    }
}
