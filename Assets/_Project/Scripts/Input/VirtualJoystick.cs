using UnityEngine;
using UnityEngine.EventSystems;

namespace Lukamari.Input
{
    /// <summary>
    /// Lightweight mobile virtual joystick for left-thumb movement.
    /// Zero per-frame heap allocations.
    /// </summary>
    public sealed class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private RectTransform background;
        [SerializeField] private RectTransform handle;
        [SerializeField] private float handleRange = 1f;
        [SerializeField] private float deadZone = 0.08f;

        private Vector2 _direction;
        private Camera _uiCamera;

        public Vector2 Direction => _direction;

        private void Awake()
        {
            Canvas canvas = GetComponentInParent<Canvas>();
            if (canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay)
            {
                _uiCamera = canvas.worldCamera;
            }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            OnDrag(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (background == null)
            {
                return;
            }

            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    background, eventData.position, _uiCamera, out Vector2 localPoint))
            {
                return;
            }

            Vector2 radius = background.sizeDelta * 0.5f;
            if (radius.x <= 0f || radius.y <= 0f)
            {
                return;
            }

            Vector2 normalized = new Vector2(localPoint.x / radius.x, localPoint.y / radius.y);
            float magnitude = normalized.magnitude;

            if (magnitude < deadZone)
            {
                _direction = Vector2.zero;
            }
            else
            {
                _direction = magnitude > 1f ? normalized / magnitude : normalized;
            }

            if (handle != null)
            {
                handle.anchoredPosition = _direction * radius * handleRange;
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            _direction = Vector2.zero;
            if (handle != null)
            {
                handle.anchoredPosition = Vector2.zero;
            }
        }
    }
}
