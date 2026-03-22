using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class CameraAdaptiveSize : MonoBehaviour
{
    public float targetWidth = 10f;

    private Camera _cam;
    private float _lastAspect;

    void Awake()
    {
        _cam = GetComponent<Camera>();
    }

    void Update()
    {
        if (_cam == null) _cam = GetComponent<Camera>();

        if (_cam.orthographic)
        {
            float aspect = _cam.aspect;
            if (Mathf.Abs(aspect - _lastAspect) > 0.001f)
            {
                _lastAspect = aspect;
                _cam.orthographicSize = targetWidth / aspect / 2f;
            }
        }
    }
}
