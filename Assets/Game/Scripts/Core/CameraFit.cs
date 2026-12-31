using UnityEngine;

namespace JumpOrDie.Game
{
    public class CameraFit : MonoBehaviour
    {
        [SerializeField] private Camera targetCamera;
        [SerializeField] private GridManager grid;
        [SerializeField] private float padding = 0.65f;

        private readonly Vector3[] boundsCorners = new Vector3[8];
        private Vector3 cameraOffset;
        private int lastWidth;
        private int lastHeight;

        private void Awake()
        {
            if (targetCamera == null)
            {
                targetCamera = GetComponent<Camera>();
            }

            if (grid == null)
            {
                grid = FindObjectOfType<GridManager>();
            }
        }

        private void Start()
        {
            cameraOffset = targetCamera.transform.position - grid.WorldBounds.center;
            FitGrid();
        }

        private void LateUpdate()
        {
            if (Screen.width != lastWidth || Screen.height != lastHeight)
            {
                FitGrid();
            }
        }

        private void FitGrid()
        {
            if (targetCamera == null || grid == null || Screen.width == 0 || Screen.height == 0)
            {
                return;
            }

            Bounds bounds = grid.WorldBounds;
            Vector3 center = bounds.center;
            targetCamera.transform.position = center + cameraOffset;
            targetCamera.transform.LookAt(center);
            targetCamera.aspect = (float)Screen.width / Screen.height;

            Vector3 min = bounds.min;
            Vector3 max = bounds.max;
            float minX = float.PositiveInfinity;
            float maxX = float.NegativeInfinity;
            float minY = float.PositiveInfinity;
            float maxY = float.NegativeInfinity;

            for (int cornerIndex = 0; cornerIndex < boundsCorners.Length; cornerIndex++)
            {
                boundsCorners[cornerIndex] = new Vector3(
                    (cornerIndex & 1) == 0 ? min.x : max.x,
                    (cornerIndex & 2) == 0 ? min.y : max.y,
                    (cornerIndex & 4) == 0 ? min.z : max.z);
                Vector3 viewPoint = targetCamera.transform.InverseTransformPoint(boundsCorners[cornerIndex]);
                minX = Mathf.Min(minX, viewPoint.x);
                maxX = Mathf.Max(maxX, viewPoint.x);
                minY = Mathf.Min(minY, viewPoint.y);
                maxY = Mathf.Max(maxY, viewPoint.y);
            }

            float requiredHeight = maxY - minY;
            float requiredWidth = maxX - minX;
            float verticalSize = requiredHeight * 0.5f;
            float horizontalSize = requiredWidth / (2f * targetCamera.aspect);
            targetCamera.orthographicSize = Mathf.Max(verticalSize, horizontalSize) + padding;
            lastWidth = Screen.width;
            lastHeight = Screen.height;
        }
    }
}