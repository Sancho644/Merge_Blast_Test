using System.Collections;
using UnityEngine;

namespace MergeBlast
{
    public sealed class ShieldView : MonoBehaviour
    {
        internal static readonly Color Cyan = new Color32(0, 217, 255, 255);
        private static readonly Color Accent = new Color32(181, 250, 255, 255);
        private static readonly Vector2 FieldSize = new(0.91f, 0.56f);
        private static readonly Vector3 FieldOffset = Vector3.up * 0.10f;

        [SerializeField] private Transform _cannon;
        [SerializeField] private Material _lineMaterial;
        [SerializeField] private Sprite _spark;

        private Transform _field;
        private Transform _effects;
        private LineRenderer[] _segments;
        private float _expandedAt = float.NegativeInfinity;
        private int _revision;
        private bool _suspended;
        private float _suspendedAt;
        private float _timeOffset;
        private float EffectTime => (_suspended ? _suspendedAt : Time.unscaledTime) - _timeOffset;

        internal static Transform CreateArmor(Transform parent, Material material, float radius)
        {
            var armor = new GameObject("Shield Ball Armor").transform;
            armor.SetParent(parent, false);
            const int segments = 4;
            for (int i = 0; i < segments; i++)
            {
                Arc(armor, material, "Armor Segment", Vector2.one * 1.33f,
                    i * 90f + 18f, 54f, radius * 0.18f, new Color(0f, 0.85f, 1f, 0.26f), 13);
                Arc(armor, material, "Armor Edge", Vector2.one * 1.33f,
                    i * 90f + 18f, 54f, radius * 0.10f, Cyan, 14);
                Arc(armor, material, "Armor Accent", Vector2.one * 1.33f,
                    i * 90f + 22f, 12f, radius * 0.12f, Accent, 15);
            }
            return armor;
        }

        internal void PlayAcquire(Vector2 origin, float radius, int charges, int capacity)
        {
            SetCharges(charges, capacity);
            _expandedAt = EffectTime;
            var burst = NewEffect("ShieldAcquire", origin);
            foreach (int offset in new[] { 0, 90, 180, 270 })
            {
                var shard = Arc(burst, _lineMaterial, "Armor Fragment", Vector2.one * radius * 1.36f,
                    offset + 18f, 46f, 0.048f, Cyan, 20);
                StartCoroutine(Expand(shard, 0.26f, 1.4f));
            }
            StartCoroutine(FlyEnergy(burst, origin, _revision));
        }

        internal void PlayHit(Vector2 impact, int charges)
        {
            SetCharges(charges, _segments.Length);
            var root = NewEffect(charges == 0 ? "ShieldBreak" : "ShieldHit", impact);
            var flash = Spark(root, "Impact", Accent);
            var ring = Arc(root, _lineMaterial, "Impact Ring", Vector2.one * 0.26f, 0f, 360f, 0.06f, Accent, 22);
            StartCoroutine(Expand(ring, 0.19f, 2.9f));
            if (charges == 0)
            {
                var broken = NewEffect("Field Fragments", FieldCenter);
                for (int i = 0; i < 8; i++)
                {
                    var piece = Arc(broken, _lineMaterial, "Field Fragment", FieldSize, i * 45f + 4f, 28f, 0.045f, Cyan, 20);
                    StartCoroutine(Expand(piece, 0.28f, 1.5f));
                }
                DestroyAfter(broken, 0.29f);
            }
            StartCoroutine(FadeFlash(root, flash));
        }

        private Vector3 FieldCenter => _cannon.position + FieldOffset;

        private void SetCharges(int charges, int capacity)
        {
            _revision++;
            if (!_field)
            {
                _field = new GameObject("Energy Shield").transform;
                _field.SetParent(_cannon, false);
                _field.localPosition = FieldOffset;
                Arc(_field, _lineMaterial, "Field Glow", FieldSize, 0f, 360f, 0.26f,
                    new Color(0f, 0.85f, 1f, 0.13f), 9);
                Arc(_field, _lineMaterial, "Field Outline", FieldSize, 0f, 360f, 0.035f,
                    new Color(0.71f, 0.98f, 1f, 0.38f), 10);
                _segments = new LineRenderer[capacity];
                float step = 360f / capacity;
                for (int i = 0; i < capacity; i++)
                    _segments[i] = Arc(_field, _lineMaterial, "Charge " + (i + 1), FieldSize,
                        90f + i * step + 12f, step - 24f, 0.074f, Cyan, 12);
            }
            for (int i = 0; i < _segments.Length; i++)
                _segments[i].enabled = i < charges;
            _field.gameObject.SetActive(charges > 0);
        }

        private void LateUpdate()
        {
            if (_suspended || !_field || !_field.gameObject.activeSelf)
                return;
            float progress = Mathf.Clamp01((EffectTime - _expandedAt) / 0.25f);
            _field.localScale = Vector3.one * (1f + 0.24f * Mathf.Sin(Mathf.PI * progress));
        }

        private IEnumerator FlyEnergy(Transform root, Vector3 origin, int revision)
        {
            var mote = Spark(root, "Energy Mote", Accent);
            const float duration = 0.36f;
            float started = EffectTime;
            for (float t = 0f; t < 1f; t = (EffectTime - started) / duration)
            {
                mote.transform.position = Vector3.Lerp(origin, FieldCenter, t) + Vector3.up * (0.6f * Mathf.Sin(Mathf.PI * t));
                mote.transform.localScale = Vector3.one * Mathf.Lerp(0.42f, 0.24f, t);
                yield return null;
            }
            if (revision == _revision)
                _expandedAt = EffectTime;
            Destroy(root.gameObject);
        }

        private IEnumerator FadeFlash(Transform root, SpriteRenderer flash)
        {
            float started = EffectTime;
            for (float t = 0f; t < 1f; t = (EffectTime - started) / 0.2f)
            {
                Color color = Accent;
                color.a = 1f - t;
                flash.color = color;
                flash.transform.localScale = Vector3.one * Mathf.Lerp(0.28f, 0.72f, t);
                yield return null;
            }
            Destroy(root.gameObject);
        }

        private IEnumerator Expand(LineRenderer line, float duration, float scale)
        {
            var color = line.startColor;
            float started = EffectTime;
            for (float t = 0f; t < 1f && line; t = (EffectTime - started) / duration)
            {
                line.transform.localScale = Vector3.one * Mathf.Lerp(1f, scale, t);
                var faded = color;
                faded.a *= 1f - t;
                line.startColor = line.endColor = faded;
                yield return null;
            }
            if (line)
                line.enabled = false;
        }

        private void DestroyAfter(Transform root, float delay) => StartCoroutine(Expire(root, delay));

        private IEnumerator Expire(Transform root, float delay)
        {
            float until = EffectTime + delay;
            while (EffectTime < until)
                yield return null;
            Destroy(root.gameObject);
        }

        private Transform NewEffect(string effectName, Vector3 position)
        {
            if (!_effects)
            {
                _effects = new GameObject("Shield Effects").transform;
                _effects.SetParent(transform, false);
            }
            var root = new GameObject(effectName).transform;
            root.SetParent(_effects, false);
            root.position = position;
            return root;
        }

        private SpriteRenderer Spark(Transform parent, string objectName, Color color)
        {
            var renderer = new GameObject(objectName).AddComponent<SpriteRenderer>();
            renderer.transform.SetParent(parent, false);
            renderer.sprite = _spark;
            renderer.color = color;
            renderer.sortingOrder = 23;
            return renderer;
        }

        private static LineRenderer Arc(Transform parent, Material material, string objectName, Vector2 radius,
            float angle, float sweep, float width, Color color, int order)
        {
            var line = new GameObject(objectName).AddComponent<LineRenderer>();
            line.transform.SetParent(parent, false);
            line.useWorldSpace = false;
            line.sharedMaterial = material;
            line.widthMultiplier = width;
            line.startColor = line.endColor = color;
            line.sortingOrder = order;
            line.numCapVertices = 3;
            int steps = Mathf.Max(4, Mathf.CeilToInt(sweep / 6f));
            line.positionCount = steps + 1;
            for (int i = 0; i <= steps; i++)
            {
                float a = (angle + sweep * i / steps) * Mathf.Deg2Rad;
                line.SetPosition(i, new Vector3(Mathf.Cos(a) * radius.x, Mathf.Sin(a) * radius.y));
            }
            return line;
        }

        internal void SetSuspended(bool suspended)
        {
            if (_suspended == suspended)
                return;

            _suspended = suspended;
            if (suspended)
                _suspendedAt = Time.unscaledTime;
            else
                _timeOffset += Time.unscaledTime - _suspendedAt;
        }

        internal void Clear()
        {
            StopAllCoroutines();
            _suspended = false;
            _timeOffset = 0f;
            if (_field)
                _field.gameObject.SetActive(false);
            if (_effects)
            {
                _effects.gameObject.SetActive(false);
                Destroy(_effects.gameObject);
                _effects = null;
            }
            _expandedAt = float.NegativeInfinity;
        }

        private void OnDisable() => Clear();
    }
}
