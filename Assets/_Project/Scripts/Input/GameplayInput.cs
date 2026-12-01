using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace MergeBlast
{
    public sealed partial class GameplayInput : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float _dragThresholdDp = 20f;
        [SerializeField, Min(1f)] private float _referenceWidth = 1080f;
        [SerializeField] private Camera _camera;
        [SerializeField] private BallSpawner _spawner;
        [SerializeField] private bool _debugTapZone;

        private readonly List<RaycastResult> _uiHits = new();
        private TouchControl _touch;
        private Mouse _mouse;
        private int _touchId;
        private Vector2 _lastPosition;
        private Vector2 _pressedAt;
        private double _pressedTime;
        private BombBall _pressedBomb;
        private TapResult _selectionResult;
        private bool _dragging;
        private bool _acceptInput;

        public event Action<float> Dragged;

        public void SetAcceptInput(bool acceptInput)
        {
            CancelPointer(TapResult.BattleReset);
            _acceptInput = acceptInput;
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

            CancelPointer(TapResult.PointerLost);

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
            {
                TraceTap("down", position, null, TapResult.UiOnDown, 0d, Vector2.zero);
                return false;
            }

            _lastPosition = _pressedAt = position;
            _pressedTime = Time.unscaledTimeAsDouble;
            var bomb = _spawner.ActiveBomb;
            if (!_camera || !_camera.pixelRect.Contains(position))
                _selectionResult = TapResult.OutsideCamera;
            else if (!bomb)
                _selectionResult = TapResult.NoActiveBomb;
            else if (!bomb.IsWithinTapZone(_camera.ScreenToWorldPoint(position)))
                _selectionResult = TapResult.OutsideTapZone;
            else
            {
                _pressedBomb = bomb;
                _selectionResult = TapResult.Selected;
            }
            TraceTap("down", position, _pressedBomb, _selectionResult, 0d, Vector2.zero);
            return true;
        }

        private void EndPointer(Vector2 position, bool released)
        {
            var bomb = _pressedBomb;
            double duration = Time.unscaledTimeAsDouble - _pressedTime;
            Vector2 movement = position - _pressedAt;
            TapResult result = ClassifyRelease(position, released, duration, movement);
            ResetPointer();
            if (result == TapResult.Selected)
                result = bomb.TryDetonate() ? TapResult.Detonated : TapResult.BombTimedOut;
            TraceTap("up", position, bomb, result, duration, movement);
        }

        private TapResult ClassifyRelease(Vector2 position, bool released, double duration, Vector2 movement)
        {
            if (!released)
                return TapResult.PointerLost;
            if (_dragging || (IsBombGesture && movement.sqrMagnitude > DragThresholdSquared()))
                return TapResult.Swipe;
            if (_selectionResult != TapResult.Selected)
                return _selectionResult;
            if (_pressedBomb?.State == BombBall.Outcome.TimedOut)
                return TapResult.BombTimedOut;
            if (!_pressedBomb || _pressedBomb != _spawner.ActiveBomb)
                return TapResult.TargetUnavailable;
            if (duration > _spawner.BombTapDuration)
                return TapResult.HeldTooLong;
            return IsOverUi(position) ? TapResult.UiOnUp : TapResult.Selected;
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

        private bool IsBombGesture => _selectionResult == TapResult.Selected;

        private float DragThresholdDp(bool bombGesture) =>
            bombGesture ? _spawner.BombTapDragThresholdDp : _dragThresholdDp;

        private float DragThresholdPixels(bool bombGesture)
        {
            float pixelsPerDp = Screen.dpi > 0f ? Screen.dpi / 160f : Screen.width / _referenceWidth;
            return DragThresholdDp(bombGesture) * pixelsPerDp;
        }

        private float DragThresholdSquared()
        {
            float threshold = DragThresholdPixels(IsBombGesture);
            return threshold * threshold;
        }

        private void ReadDrag(Vector2 position)
        {
            Vector2 delta = position - _lastPosition;
            if (!_dragging)
            {
                bool bombGesture = IsBombGesture;
                float distanceSquared = (position - _pressedAt).sqrMagnitude;
                float thresholdSquared = DragThresholdSquared();
                bool startsSwipe = bombGesture ? distanceSquared > thresholdSquared : distanceSquared >= thresholdSquared;
                if (!startsSwipe)
                {
                    if (bombGesture)
                        _lastPosition = position;
                    return;
                }

                _dragging = true;
                if (bombGesture)
                {
                    // Skip the part of this movement segment that lies inside the tap dead zone.
                    Vector2 previous = _lastPosition - _pressedAt;
                    Vector2 direction = delta.normalized;
                    float projection = Vector2.Dot(previous, direction);
                    float radiusRemainder = Mathf.Max(0f, thresholdSquared - previous.sqrMagnitude);
                    float insideDistance = Mathf.Sqrt(projection * projection + radiusRemainder) - projection;
                    delta = direction * Mathf.Max(0f, delta.magnitude - insideDistance);
                }
            }

            _lastPosition = position;
            if (delta.x != 0f)
                Dragged?.Invoke(delta.x);
        }

        private void OnApplicationFocus(bool focused)
        {
            if (!focused)
                CancelPointer(TapResult.FocusLost);
        }

        private void OnDisable()
        {
            CancelPointer(TapResult.Disabled);
            ClearTapDebugVisual();
        }

        private void CancelPointer(TapResult reason)
        {
            if (_debugTapZone && (_touch != null || _mouse != null))
            {
                Vector2 position = _lastPosition;
                if (_touch != null && _touch.device.added)
                    position = _touch.position.ReadValue();
                else if (_mouse != null && _mouse.added)
                    position = _mouse.position.ReadValue();
                TraceTap("cancel", position, _pressedBomb, reason,
                    Time.unscaledTimeAsDouble - _pressedTime, position - _pressedAt);
            }
            ResetPointer();
        }

        private void ResetPointer()
        {
            _touch = null;
            _mouse = null;
            _dragging = false;
            _pressedBomb = null;
        }
    }
}
