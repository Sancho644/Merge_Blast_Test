using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace MergeBlast
{
    public sealed class GameplayInput : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float _dragThresholdDp = 20f;
        [SerializeField, Min(1f)] private float _referenceWidth = 1080f;
        [SerializeField] private Camera _camera;
        [SerializeField] private LayerMask _bombMask;

        private const double TapDuration = 0.25;

        private readonly List<RaycastResult> _uiHits = new();
        private TouchControl _touch;
        private Mouse _mouse;
        private int _touchId;
        private Vector2 _lastPosition;
        private Vector2 _pressedAt;
        private double _pressedTime;
        private BombBall _pressedBomb;
        private bool _dragging;
        private bool _acceptInput;

        public event Action<float> Dragged;

        public void SetAcceptInput(bool acceptInput)
        {
            _acceptInput = acceptInput;
            ResetPointer();
        }

        private void Update()
        {
            if (!_acceptInput)
                return;

            if (_touch != null && _touch.device.added && _touch.touchId.ReadValue() == _touchId)
            {
                Vector2 position = _touch.position.ReadValue();
                if (_touch.press.isPressed)
                    ReadDrag(position);
                else
                    EndPointer(position, _touch.phase.ReadValue() == UnityEngine.InputSystem.TouchPhase.Ended);
                return;
            }

            if (_mouse != null && _mouse.added)
            {
                Vector2 position = _mouse.position.ReadValue();
                if (_mouse.leftButton.isPressed)
                    ReadDrag(position);
                else
                    EndPointer(position, _mouse.leftButton.wasReleasedThisFrame);
                return;
            }

            ResetPointer();

            var touchscreen = Touchscreen.current;
            if (touchscreen != null)
            {
                foreach (var touch in touchscreen.touches)
                {
                    if (!touch.press.wasPressedThisFrame || !touch.press.isPressed)
                        continue;

                    if (BeginPointer(touch.position.ReadValue()))
                    {
                        _touch = touch;
                        _touchId = touch.touchId.ReadValue();
                        return;
                    }
                }
            }

            var mouse = Mouse.current;
            if (mouse != null && mouse.leftButton.wasPressedThisFrame && mouse.leftButton.isPressed &&
                BeginPointer(mouse.position.ReadValue()))
                _mouse = mouse;
        }

        private bool BeginPointer(Vector2 position)
        {
            if (IsOverUi(position))
                return false;

            _lastPosition = _pressedAt = position;
            _pressedTime = Time.unscaledTimeAsDouble;
            if (_camera && _camera.pixelRect.Contains(position))
            {
                var hit = Physics2D.OverlapPoint(_camera.ScreenToWorldPoint(position), _bombMask);
                if (hit)
                    hit.TryGetComponent(out _pressedBomb);
            }
            return true;
        }

        private void EndPointer(Vector2 position, bool released)
        {
            var bomb = _pressedBomb;
            bool tap = released && !_dragging && bomb && Time.unscaledTimeAsDouble - _pressedTime <= TapDuration &&
                (position - _pressedAt).sqrMagnitude <= DragThresholdSquared() && !IsOverUi(position);
            ResetPointer();
            if (tap)
                bomb.TryDetonate();
        }

        private bool IsOverUi(Vector2 position)
        {
            var events = EventSystem.current;
            if (events == null)
                return false;

            events.RaycastAll(new PointerEventData(events) { position = position }, _uiHits);
            bool overUi = _uiHits.Count > 0;
            _uiHits.Clear();
            return overUi;
        }

        private float DragThresholdSquared()
        {
            float pixelsPerDp = Screen.dpi > 0f ? Screen.dpi / 160f : Screen.width / _referenceWidth;
            float threshold = _dragThresholdDp * pixelsPerDp;
            return threshold * threshold;
        }

        private void ReadDrag(Vector2 position)
        {
            Vector2 delta = position - _lastPosition;
            if (!_dragging)
            {
                if (delta.sqrMagnitude < DragThresholdSquared())
                    return;

                _dragging = true;
            }

            _lastPosition = position;
            if (delta.x != 0f)
                Dragged?.Invoke(delta.x);
        }

        private void OnApplicationFocus(bool focused)
        {
            if (!focused)
                ResetPointer();
        }

        private void OnDisable() => ResetPointer();

        private void ResetPointer()
        {
            _touch = null;
            _mouse = null;
            _dragging = false;
            _pressedBomb = null;
        }
    }
}
