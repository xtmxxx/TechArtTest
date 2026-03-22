using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class CameraAdaptiveSize : MonoBehaviour
{
    public float targetWidth = 10f; // ∆елаема€ ширина видимой области

    void Update()
    {
        Camera cam = GetComponent<Camera>();
        if (cam.orthographic)
        {
            // ¬ычисл€ем размер ортографики исход€ из текущего Aspect Ratio
            // Ёто гарантирует, что по горизонтали всегда влезет нужный кусок сцены
            cam.orthographicSize = targetWidth / cam.aspect / 2f;
        }
    }
}
