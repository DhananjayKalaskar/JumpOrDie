using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float jumpDuration = 0.14f;
    private int curX, curZ;
    private bool isJumping = false;

    public void Init(int startX, int startZ)
    {
        curX = startX;
        curZ = startZ;
    }

    private void OnEnable() => EventsManager.OnMoveInput += HandleMove;
    private void OnDisable() => EventsManager.OnMoveInput -= HandleMove;

    private void HandleMove(Vector2Int dir)
    {
        if (isJumping || GameManager.Instance.CurrentState != GameState.Playing) return;

        DifficultyConfig cfg = DifficultyManager.Instance.GetConfig();
        int score = ScoreManager.Instance != null ? ScoreManager.Instance.Score : 0;
        float currentDelay = Mathf.Max(cfg.minCrumbleDelay, cfg.baseCrumbleDelay - (score * cfg.speedRampPerPoint));

        FloorTile current = GridManager.Instance.GetTile(curX, curZ);
        if (current != null) current.TriggerCrumble(currentDelay);

        curX += dir.x;
        curZ += dir.y;
        FloorTile next = GridManager.Instance.GetTile(curX, curZ);

        if (next == null || !next.isAvailable)
        {
            StartCoroutine(FallOffRoutine());
            GameManager.Instance.TriggerGameOver();
            return;
        }

        StartCoroutine(JumpRoutine(next.transform.position + Vector3.up * 0.45f));
    }

    private IEnumerator JumpRoutine(Vector3 targetPos)
    {
        isJumping = true;
        EventsManager.RaisePlayerJump();

        Vector3 startPos = transform.position;
        float elapsed = 0f;

        while (elapsed < jumpDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / jumpDuration;
            Vector3 pos = Vector3.Lerp(startPos, targetPos, t);
            pos.y += Mathf.Sin(t * Mathf.PI) * 0.75f;
            transform.position = pos;
            yield return null;
        }

        transform.position = targetPos;
        isJumping = false;
        ScoreManager.Instance.AddScore(1);
    }

    private IEnumerator FallOffRoutine()
    {
        isJumping = true;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime;
            transform.position += Vector3.down * 8f * Time.deltaTime;
            transform.Rotate(Vector3.right * 300f * Time.deltaTime);
            yield return null;
        }
    }
}
