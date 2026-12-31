using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace JumpOrDie.Game
{
    public class PlayerInput : MonoBehaviour
    {
        [SerializeField] private PlayerController player;
        [SerializeField] private float swipeThreshold = 45f;

        private Vector2 pointerStart;
        private bool isDragging;
        private bool ignoreTouch;
        private EventSystem pointerEventSystem;
        private PointerEventData pointerEventData;
        private readonly List<RaycastResult> raycastResults = new List<RaycastResult>();

        private void Start()
        {
            pointerEventSystem = EventSystem.current;
            if (pointerEventSystem != null)
            {
                pointerEventData = new PointerEventData(pointerEventSystem);
            }
        }

        private void Update()
        {
            if (ReadKeyboard())
            {
                return;
            }

            ReadTouch();
            ReadMouse();
        }

        private bool ReadKeyboard()
        {
            if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
                return SendMove(Vector2Int.up);
            if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
                return SendMove(Vector2Int.down);
            if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
                return SendMove(Vector2Int.left);
            if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
                return SendMove(Vector2Int.right);
            return false;
        }

        private void ReadTouch()
        {
            if (Input.touchCount == 0)
            {
                return;
            }

            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                pointerStart = touch.position;
                ignoreTouch = IsPointerOverButton(touch.position, touch.fingerId);
            }
            else if (touch.phase == TouchPhase.Ended && !ignoreTouch)
            {
                EvaluateSwipe(touch.position - pointerStart);
            }
        }

        private void ReadMouse()
        {
            if (Input.GetMouseButtonDown(0))
            {
                if (IsPointerOverButton(Input.mousePosition, -1))
                {
                    isDragging = false;
                    return;
                }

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
            if (delta.magnitude < swipeThreshold)
            {
                return;
            }

            if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
            {
                SendMove(delta.x > 0 ? Vector2Int.right : Vector2Int.left);
            }
            else
            {
                SendMove(delta.y > 0 ? Vector2Int.up : Vector2Int.down);
            }
        }

        private bool SendMove(Vector2Int direction)
        {
            if (player != null)
            {
                player.RequestMove(direction);
            }
            return true;
        }

        private bool IsPointerOverButton(Vector2 screenPosition, int pointerId)
        {
            if (pointerEventSystem == null || pointerEventData == null)
            {
                return false;
            }

            pointerEventData.position = screenPosition;
            pointerEventData.pointerId = pointerId;
            raycastResults.Clear();
            pointerEventSystem.RaycastAll(pointerEventData, raycastResults);

            foreach (RaycastResult result in raycastResults)
            {
                if (result.gameObject.GetComponentInParent<Button>() != null)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
