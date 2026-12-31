using System.Collections;
using UnityEngine;

namespace JumpOrDie.Game
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private float jumpHeight = 0.75f;
        [SerializeField] private float jumpDuration = 0.22f;
        [SerializeField] private Animator visualAnimator;

        private GridManager grid;
        private int gridX;
        private int gridZ;
        private bool isJumping;
        private Vector2Int bufferedMove;
        public bool IsJumping => isJumping;

        public void Initialize(GridManager gridManager, int startX, int startZ)
        {
            StopAllCoroutines();
            grid = gridManager;
            if (visualAnimator == null)
            {
                visualAnimator = GetComponentInChildren<Animator>();
            }

            if (visualAnimator != null)
            {
                visualAnimator.ResetTrigger("Jump");
                visualAnimator.ResetTrigger("Land");
                visualAnimator.ResetTrigger("Fall");
                visualAnimator.Play("Player_Idle", 0, 0f);
                visualAnimator.Update(0f);
            }

            gridX = startX;
            gridZ = startZ;
            isJumping = false;
            bufferedMove = Vector2Int.zero;

            Tile startTile = grid.GetTile(gridX, gridZ);
            transform.position = startTile.transform.position + Vector3.up * 0.55f;
        }

        public void RequestMove(Vector2Int direction)
        {
            if (GameManager.Instance != null && !GameManager.Instance.IsGameActive)
            {
                return;
            }

            if (isJumping)
            {
                bufferedMove = direction;
                return;
            }

            TryMove(direction);
        }

        private void TryMove(Vector2Int direction)
        {
            int nextX = gridX + direction.x;
            int nextZ = gridZ + direction.y;
            if (!grid.IsInsideGrid(nextX, nextZ))
            {
                PlayVisual("Fall");
                GameManager.Instance.EndGame();
                return;
            }

            Tile nextTile = grid.GetTile(nextX, nextZ);
            if (nextTile == null || !nextTile.IsStanding)
            {
                PlayVisual("Fall");
                GameManager.Instance.EndGame();
                return;
            }

            grid.PlayerLeftTile(gridX, gridZ);
            gridX = nextX;
            gridZ = nextZ;
            if (GameManager.Instance != null)
            {
                GameManager.Instance.PlayJumpSound();
            }

            PlayVisual("Jump");
            StartCoroutine(JumpRoutine(nextTile.transform.position + Vector3.up * 0.55f));
        }

        private IEnumerator JumpRoutine(Vector3 targetPosition)
        {
            isJumping = true;
            Vector3 startPosition = transform.position;
            float elapsed = 0f;

            while (elapsed < jumpDuration)
            {
                elapsed += Time.deltaTime;
                float progress = Mathf.Clamp01(elapsed / jumpDuration);
                Vector3 position = Vector3.Lerp(startPosition, targetPosition, progress);
                position.y += Mathf.Sin(progress * Mathf.PI) * jumpHeight;
                transform.position = position;
                yield return null;
            }

            transform.position = targetPosition;
            Tile landedTile = grid.GetTile(gridX, gridZ);
            if (landedTile == null || !landedTile.IsStanding)
            {
                isJumping = false;
                PlayVisual("Fall");
                GameManager.Instance.EndGame();
                yield break;
            }

            isJumping = false;
            if (GameManager.Instance != null)
            {
                GameManager.Instance.PlayLandSound();
            }

            PlayVisual("Land");
            grid.PlayerLanded(landedTile);

            if (bufferedMove != Vector2Int.zero && GameManager.Instance.IsGameActive)
            {
                Vector2Int nextMove = bufferedMove;
                bufferedMove = Vector2Int.zero;
                TryMove(nextMove);
            }
        }

        public bool IsStandingOnTile(Tile tile)
        {
            return tile != null && !isJumping && gridX == tile.GridX && gridZ == tile.GridZ;
        }

        private void PlayVisual(string trigger)
        {
            if (visualAnimator != null)
            {
                visualAnimator.SetTrigger(trigger);
            }
        }
    }
}
