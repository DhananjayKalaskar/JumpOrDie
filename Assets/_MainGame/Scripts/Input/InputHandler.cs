using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputHandler : MonoBehaviour
{
    [SerializeField] private float swipeThreshold = 45f;
    private Vector2 pointerStart;
    private bool isDragging = false;

    private void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.CurrentState != GameState.Playing)
            return;

        // 1. Desktop Keyboard
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
            EventsManager.RaiseMoveInput(Vector2Int.up);
        else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
            EventsManager.RaiseMoveInput(Vector2Int.down);
        else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
            EventsManager.RaiseMoveInput(Vector2Int.left);
        else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
            EventsManager.RaiseMoveInput(Vector2Int.right);

        // 2. Touch (Mobile Browsers)
        if (Input.touchCount > 0)
        {
            Touch t = Input.GetTouch(0);
            if (t.phase == TouchPhase.Began) pointerStart = t.position;
            else if (t.phase == TouchPhase.Ended) EvaluateSwipe(t.position - pointerStart);
            return;
        }

        // 3. Mouse Drag Fallback (WebGL Desktop Testing)
        if (Input.GetMouseButtonDown(0))
        {
            pointerStart = Input.mousePosition;
            isDragging = true;
        }
        else if (Input.GetMouseButtonUp(0) && isDragging)
        {
            isDragging = false;
            EvaluateSwipe((Vector2)Input.mousePosition - pointerStart);
        }
    }

    private void EvaluateSwipe(Vector2 delta)
    {
        if (delta.magnitude < swipeThreshold) return;

        if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
            EventsManager.RaiseMoveInput(delta.x > 0 ? Vector2Int.right : Vector2Int.left);
        else
            EventsManager.RaiseMoveInput(delta.y > 0 ? Vector2Int.up : Vector2Int.down);
    }
}
