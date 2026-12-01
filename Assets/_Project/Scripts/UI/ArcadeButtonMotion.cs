using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MergeBlast
{
    [RequireComponent(typeof(Button))]
    public sealed class ArcadeButtonMotion : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        [SerializeField] private RectTransform _visual;
        private Button _button;
        private bool _pressed;
        private float _scale;

        private void Awake() => _button = GetComponent<Button>();
        private void OnEnable() => ResetVisual();
        private void OnDisable() => ResetVisual();

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_button.IsInteractable() && eventData.button == PointerEventData.InputButton.Left)
                _pressed = true;
        }

        public void OnPointerUp(PointerEventData eventData) => _pressed = false;
        public void OnPointerExit(PointerEventData eventData) => _pressed = false;

        private void OnApplicationFocus(bool focused)
        {
            if (!focused)
                ResetVisual();
        }

        private void Update()
        {
            float target = _pressed && _button.IsInteractable() ? .94f : 1f;
            if (_scale == target)
                return;
            _scale = Mathf.MoveTowards(_scale, target, Time.unscaledDeltaTime * 1.4f);
            _visual.localScale = Vector3.one * _scale;
        }

        private void ResetVisual()
        {
            _pressed = false;
            _scale = 1f;
            if (_visual)
                _visual.localScale = Vector3.one;
        }
    }
}
