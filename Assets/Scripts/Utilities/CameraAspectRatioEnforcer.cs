using UnityEngine;

namespace ChestSystem.Utilities
{
    [RequireComponent(typeof(Camera))]
    public class CameraAspectRatioEnforcer : MonoBehaviour
    {
        // Target aspect ratio (9:16 = 0.5625)
        private float targetAspect = 9.0f / 16.0f;

        void Start()
        {
            float windowAspect = (float)Screen.width / (float)Screen.height;
            float scaleHeight = windowAspect / targetAspect;
            Camera cam = GetComponent<Camera>();

            // If current window is wider than target (e.g. Desktop Monitor)
            if (scaleHeight < 1.0f)
            {
                Rect rect = cam.rect;
                rect.width = scaleHeight;
                rect.height = 1.0f;
                rect.x = (1.0f - scaleHeight) / 2.0f;
                rect.y = 0;
                cam.rect = rect;
            }
            else // If window is taller than target (Mobile)
            {
                float scaleWidth = 1.0f / scaleHeight;
                Rect rect = cam.rect;
                rect.width = 1.0f;
                rect.height = scaleWidth;
                rect.x = 0;
                rect.y = (1.0f - scaleWidth) / 2.0f;
                cam.rect = rect;
            }
        }
    }
}