using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EchoFault.Systems
{
    /// <summary>
    /// Instant-trigger minimal Liquid Glass touch button that fires immediately on PointerDown
    /// and plays a smooth tactile press animation using Time.unscaledDeltaTime.
    /// </summary>
    public class PressTouchButton : MonoBehaviour,
        IPointerDownHandler,
        IPointerUpHandler,
        IPointerExitHandler,
        ICancelHandler
    {
        private const int NoPointer = int.MinValue;

        [Header("Liquid Glass Visuals")]
        [SerializeField] private Graphic targetGraphic;
        [SerializeField] private Graphic borderGraphic;
        [SerializeField] private Graphic glowGraphic;
        [SerializeField] private Graphic symbolGraphic;

        [SerializeField] private Color normalSurfaceColor = new Color(0.06f, 0.09f, 0.14f, 0.48f);
        [SerializeField] private Color pressedSurfaceColor = new Color(0.11f, 0.22f, 0.32f, 0.70f);
        [SerializeField] private Color normalBorderColor = new Color(0.60f, 0.90f, 1f, 0.24f);
        [SerializeField] private Color pressedBorderColor = new Color(0.45f, 0.94f, 1f, 0.85f);
        [SerializeField] private Color normalGlowColor = new Color(0.40f, 0.90f, 1f, 0f);
        [SerializeField] private Color pressedGlowColor = new Color(0.40f, 0.90f, 1f, 0.36f);
        [SerializeField] private Color normalSymbolColor = new Color(0.86f, 0.95f, 1f, 0.80f);
        [SerializeField] private Color pressedSymbolColor = new Color(1f, 1f, 1f, 1f);

        [Header("Touch Feedback")]
        [SerializeField] private float pressedScale = 0.93f;
        [SerializeField] private float visualLerpSpeed = 18f;
        [SerializeField] private float minTapVisualDuration = 0.08f;

        [SerializeField] private UnityEvent onPressed = new UnityEvent();

        private int _activePointerId = NoPointer;
        private Vector3 _baseScale = Vector3.one;
        private bool _isPressed;
        private float _tapVisualTimer;
        private float _pressBlend;

        public UnityEvent OnPressed => onPressed;

        private void Awake()
        {
            if (targetGraphic == null)
            {
                targetGraphic = GetComponent<Graphic>();
            }

            _baseScale = transform.localScale;
            ApplyVisualBlend(0f);
        }

        private void Update()
        {
            if (_tapVisualTimer > 0f)
            {
                _tapVisualTimer = Mathf.Max(0f, _tapVisualTimer - Time.unscaledDeltaTime);
            }

            float targetBlend = (_isPressed || _tapVisualTimer > 0f) ? 1f : 0f;
            if (!Mathf.Approximately(_pressBlend, targetBlend))
            {
                _pressBlend = Mathf.MoveTowards(_pressBlend, targetBlend, Time.unscaledDeltaTime * visualLerpSpeed);
                ApplyVisualBlend(_pressBlend);
            }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_activePointerId != NoPointer)
            {
                return;
            }

            _activePointerId = eventData.pointerId;
            _isPressed = true;
            _tapVisualTimer = minTapVisualDuration;
            onPressed?.Invoke();
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.pointerId == _activePointerId)
            {
                Release();
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (eventData.pointerId == _activePointerId)
            {
                Release();
            }
        }

        public void OnCancel(BaseEventData eventData)
        {
            Release();
        }

        private void OnDisable()
        {
            Release();
            _tapVisualTimer = 0f;
            _pressBlend = 0f;
            ApplyVisualBlend(0f);
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus)
            {
                Release();
            }
        }

        private void Release()
        {
            _activePointerId = NoPointer;
            _isPressed = false;
        }

        private void ApplyVisualBlend(float t)
        {
            transform.localScale = Vector3.Lerp(_baseScale, _baseScale * pressedScale, t);

            if (targetGraphic != null)
            {
                targetGraphic.color = Color.Lerp(normalSurfaceColor, pressedSurfaceColor, t);
            }

            if (borderGraphic != null)
            {
                borderGraphic.color = Color.Lerp(normalBorderColor, pressedBorderColor, t);
            }

            if (glowGraphic != null)
            {
                glowGraphic.color = Color.Lerp(normalGlowColor, pressedGlowColor, t);
            }

            if (symbolGraphic != null)
            {
                symbolGraphic.color = Color.Lerp(normalSymbolColor, pressedSymbolColor, t);
            }
        }
    }
}
