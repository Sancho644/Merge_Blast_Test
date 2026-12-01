using System;
using UnityEngine;

namespace MergeBlast
{
    public sealed partial class GameplayInput
    {
        private enum TapResult
        {
            Selected, Detonated, OutsideCamera, NoActiveBomb, OutsideTapZone, HeldTooLong,
            Swipe, UiOnDown, UiOnUp, TargetUnavailable, BombTimedOut,
            PointerLost, BattleReset, FocusLost, Disabled
        }

        private LineRenderer _tapDebugCircle;
        private Material _tapDebugMaterial;
        private string _debugSelectedId;

        private void TraceTap(string phase, Vector2 cursor, BombBall target, TapResult result,
            double duration, Vector2 movement)
        {
            if (!_debugTapZone)
                return;

            if (phase == "down")
                _debugSelectedId = target ? target.GetEntityId().ToString() : "none";
            var bomb = target ? target : _spawner.ActiveBomb;
            Vector2 world = _camera ? _camera.ScreenToWorldPoint(cursor) : new Vector2(float.NaN, float.NaN);
            Vector2 visual = bomb ? bomb.TapCenter : new Vector2(float.NaN, float.NaN);
            Vector2 physical = bomb ? bomb.Position : new Vector2(float.NaN, float.NaN);
            int nominal = bomb ? bomb.Nominal : 0;
            float radius = bomb ? bomb.TapRadius : float.NaN;
            bool bombGesture = result != TapResult.UiOnDown && IsBombGesture;
            string kind = _dragging || result == TapResult.Swipe ? "Swipe" :
                result == TapResult.Detonated ? "BombTap" : bombGesture ? "BombTapCandidate" : "OrdinaryPointer";
            var coordinates = FormattableString.Invariant(
                $"screen=({cursor.x:F2},{cursor.y:F2}) world=({world.x:F4},{world.y:F4}) visual=({visual.x:F4},{visual.y:F4}) physical=({physical.x:F4},{physical.y:F4})");
            var gesture = FormattableString.Invariant(
                $"distance={Vector2.Distance(world, visual):F4} radius={radius:F4} duration={duration:F5} limit={_spawner.BombTapDuration:F3} delta=({movement.x:F2},{movement.y:F2}) dragThreshold={DragThresholdPixels(bombGesture):F2} dragThresholdDp={DragThresholdDp(bombGesture):F2} gesture={kind}");
            Debug.Log($"[BombTap] phase={phase} result={result} frame={Time.frameCount} target={_debugSelectedId ?? "none"} nominal={nominal} {coordinates} {gesture}", this);
        }

        private void LateUpdate()
        {
            var bomb = _debugTapZone ? _spawner.ActiveBomb : null;
            if (!bomb)
            {
                if (_tapDebugCircle)
                    _tapDebugCircle.enabled = false;
                return;
            }

            if (!_tapDebugCircle)
                CreateTapDebugCircle();
            _tapDebugCircle.transform.position = bomb.TapCenter;
            _tapDebugCircle.transform.localScale = Vector3.one * bomb.TapRadius;
            _tapDebugCircle.enabled = true;
        }

        private void CreateTapDebugCircle()
        {
            const int sides = 72;
            var root = new GameObject("Debug Tap Zone") { hideFlags = HideFlags.DontSave };
            root.transform.SetParent(transform, false);
            _tapDebugCircle = root.AddComponent<LineRenderer>();
            _tapDebugMaterial = new Material(Shader.Find("Sprites/Default")) { hideFlags = HideFlags.DontSave };
            _tapDebugCircle.sharedMaterial = _tapDebugMaterial;
            _tapDebugCircle.useWorldSpace = false;
            _tapDebugCircle.loop = true;
            _tapDebugCircle.widthMultiplier = 0.024f;
            _tapDebugCircle.startColor = _tapDebugCircle.endColor = new Color32(255, 223, 88, 255);
            _tapDebugCircle.sortingOrder = 100;
            _tapDebugCircle.positionCount = sides;
            for (int i = 0; i < sides; i++)
            {
                float angle = i * (2f * Mathf.PI / sides);
                _tapDebugCircle.SetPosition(i, new Vector3(Mathf.Cos(angle), Mathf.Sin(angle)));
            }
        }

        private void ClearTapDebugVisual()
        {
            if (_tapDebugCircle)
            {
                _tapDebugCircle.enabled = false;
                Destroy(_tapDebugCircle.gameObject);
            }
            if (_tapDebugMaterial)
                Destroy(_tapDebugMaterial);
            _tapDebugCircle = null;
            _tapDebugMaterial = null;
        }
    }
}
