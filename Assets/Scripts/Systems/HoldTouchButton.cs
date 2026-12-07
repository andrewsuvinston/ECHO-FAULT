using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EchoFault.Systems
{
    /// <summary>
    /// Holdable minimal Liquid Glass touch button using EventSystem pointer interfaces.
    /// Tracks pointerId so multi-touch stays isolated and clears state on exit,
    /// cancel, disable, or focus loss to prevent stuck movement inputs.
    /// </summary>
    public class HoldTouchButton : MonoBehaviour,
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

        [SerializeField] private Color normalSurfaceColor = new Color(0.06f, 0.09f, 0.14f, 0.45f);
        [SerializeField] private Color pressedSurfaceColor = new Color(0.11f, 0.20f, 0.29f, 0.66f);
        [SerializeField] private Color normalBorderColor = new Color(0.60f, 0.90f, 1f, 0.20f);
        [SerializeField] private Color pressedBorderColor = new Color(0.45f, 0.94f, 1f, 0.78f);
        [SerializeField] private Color normalGlowColor = new Color(0.40f, 0.90f, 1f, 0f);
        [SerializeField] private Color pressedGlowColor = new Color(0.40f, 0.90f, 1f, 0.34f);
        [SerializeField] private Color normalSymbolColor = new Color(0.84f, 0.94f, 1f, 0.76f);
        [SerializeField] private Color pressedSymbolColor = new Color(1f, 1f, 1f, 1f);

        [Header("Touch Feedback")]
        [SerializeField] private float pressedScale = 0.93f;
        [SerializeField] private float visualLerpSpeed = 18f;

        private int _activePointerId = NoPointer;
        private Vector3 _baseScale = Vector3.one;
        private float _pressBlend;

        public bool IsPressed { get; private set; }
        public event Action<bool> OnPressedChanged;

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
            float targetBlend = IsPressed ? 1f : 0f;
            if (!Mathf.Approximately(_pressBlend, targetBlend))
            {
                _pressBlend = Mathf.MoveTowards(_pressBlend, targetBlend, Time.unscaledDeltaTime * visualLerpSpeed);
                ApplyVisualBlend(_pressBlend);
            }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (IsPressed)
            {
                return;
            }

            _activePointerId = eventData.pointerId;
            SetPressed(true);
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

        public void ForceRelease()
        {
            Release();
        }

        private void Release()
        {
            _activePointerId = NoPointer;
            SetPressed(false);
        }

        private void SetPressed(bool pressed)
        {
            if (IsPressed == pressed)
            {
                return;
            }

            IsPressed = pressed;
            OnPressedChanged?.Invoke(pressed);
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
