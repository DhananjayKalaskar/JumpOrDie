using UnityEngine;

namespace JumpOrDie.Game
{
    public class Tile : MonoBehaviour
    {
        private enum TileState
        {
            Standing,
            Cracking,
            Falling
        }

        [SerializeField] private Color crackColor = new Color(0.9f, 0.32f, 0.2f);
        [SerializeField] private float shakeAmount = 0.025f;
        [SerializeField] private float fallDuration = 0.45f;

        public int GridX { get; private set; }
        public int GridZ { get; private set; }
        public bool IsStanding => state == TileState.Standing;
        public bool IsRepairTile { get; private set; }

        private TileState state;
        private GridManager grid;
        private Renderer tileRenderer;
        private Animator tileAnimator;
        private Collider tileCollider;
        private Color baseColor;
        private Vector3 basePosition;
        private Quaternion baseRotation;
        private Transform repairIcon;

        public void Initialize(int gridX, int gridZ)
        {
            GridX = gridX;
            GridZ = gridZ;
            name = $"Tile_{gridX}_{gridZ}";
            grid = GetComponentInParent<GridManager>();
            Renderer[] renderers = GetComponentsInChildren<Renderer>(true);
            foreach (Renderer candidate in renderers)
            {
                if (candidate.enabled)
                {
                    tileRenderer = candidate;
                    break;
                }
            }

            tileAnimator = GetComponentInChildren<Animator>(true);
            tileCollider = GetComponent<Collider>();
            baseColor = tileRenderer.material.color;
            basePosition = transform.localPosition;
            baseRotation = transform.localRotation;
            CancelAndReset();
        }

        public void BeginCracking(float delay, GridManager owner)
        {
            if (state != TileState.Standing)
            {
                return;
            }

            grid = owner;
            state = TileState.Cracking;
            if (GameManager.Instance != null)
            {
                GameManager.Instance.PlayCrackSound();
            }

            PlayVisual("Crack");
            StartCoroutine(CrackRoutine(delay));
        }

        public void SetRepairTile(bool isRepair)
        {
            IsRepairTile = isRepair;
            if (isRepair)
            {
                CreateRepairIcon();
                repairIcon.gameObject.SetActive(true);
                tileRenderer.material.color = new Color(0.2f, 0.85f, 0.55f);
            }
            else
            {
                if (repairIcon != null)
                {
                    repairIcon.gameObject.SetActive(false);
                }

                tileRenderer.material.color = baseColor;
            }
        }

        public void CancelAndReset()
        {
            bool playRepair = state != TileState.Standing || IsRepairTile;
            StopAllCoroutines();
            state = TileState.Standing;
            IsRepairTile = false;
            gameObject.SetActive(true);
            transform.localPosition = basePosition;
            transform.localRotation = baseRotation;
            if (tileCollider != null)
            {
                tileCollider.enabled = true;
            }

            if (tileRenderer != null)
            {
                tileRenderer.material.color = baseColor;
            }

            if (repairIcon != null)
            {
                repairIcon.gameObject.SetActive(false);
            }

            if (playRepair)
            {
                PlayVisual("Repair");
            }
        }

        private System.Collections.IEnumerator CrackRoutine(float delay)
        {
            float elapsed = 0f;
            while (elapsed < delay)
            {
                elapsed += Time.deltaTime;
                float progress = Mathf.Clamp01(elapsed / delay);
                float shake = Mathf.Sin(Time.time * 45f) * shakeAmount * progress;
                transform.localPosition = basePosition + new Vector3(shake, 0f, -shake);
                tileRenderer.material.color = Color.Lerp(baseColor, crackColor, progress);
                yield return null;
            }

            StartCoroutine(FallRoutine());
        }

        private System.Collections.IEnumerator FallRoutine()
        {
            state = TileState.Falling;
            if (GameManager.Instance != null)
            {
                GameManager.Instance.PlayFallSound();
            }

            PlayVisual("Fall");
            if (GameManager.Instance != null)
            {
                GameManager.Instance.Effects.PlayDebris(transform.position);
            }

            if (tileCollider != null)
            {
                tileCollider.enabled = false;
            }

            grid.TileStartingToFall(this);
            if (repairIcon != null)
            {
                repairIcon.gameObject.SetActive(false);
            }

            float elapsed = 0f;
            while (elapsed < fallDuration)
            {
                elapsed += Time.deltaTime;
                float progress = Mathf.Clamp01(elapsed / fallDuration);
                transform.localPosition = basePosition + Vector3.down * progress * 2f;
                transform.Rotate(Vector3.forward, 180f * Time.deltaTime, Space.Self);
                yield return null;
            }

            gameObject.SetActive(false);
            grid.TileFinishedFalling(this);
        }

        private void CreateRepairIcon()
        {
            if (repairIcon != null)
            {
                return;
            }

            GameObject icon = new GameObject("RepairIcon");
            repairIcon = icon.transform;
            repairIcon.SetParent(transform, false);
            repairIcon.localPosition = new Vector3(0f, 0.52f, 0f);
            CreateIconBar(repairIcon, new Vector3(0.5f, 0.08f, 0.12f));
            CreateIconBar(repairIcon, new Vector3(0.12f, 0.08f, 0.5f));
        }

        private void PlayVisual(string trigger)
        {
            if (tileAnimator != null)
            {
                tileAnimator.SetTrigger(trigger);
            }
        }

        private static void CreateIconBar(Transform parent, Vector3 scale)
        {
            GameObject bar = GameObject.CreatePrimitive(PrimitiveType.Cube);
            bar.name = "RepairMark";
            bar.transform.SetParent(parent, false);
            bar.transform.localScale = scale;
            bar.GetComponent<Collider>().enabled = false;
            bar.GetComponent<Renderer>().material.color = Color.white;
        }
    }
}
