using UnityEngine;

namespace MergeBlast
{
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class ArcadeScreenMotion : MonoBehaviour
    {
        private CanvasGroup _group;
        private float _elapsed;

        private void OnEnable()
        {
            _group = GetComponent<CanvasGroup>();
            _elapsed = 0f;
            Draw(0f);
        }

        private void OnDisable()
        {
            if (_group)
                Draw(1f);
        }

        private void Update()
        {
            if (_elapsed >= 0.24f)
                return;
            _elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(_elapsed / 0.24f);
            Draw(1f - (1f - t) * (1f - t));
        }

        private void Draw(float t)
        {
            _group.alpha = Mathf.Lerp(.44f, 1f, t);
            transform.localScale = Vector3.one * Mathf.Lerp(.975f, 1f, t);
        }
    }
}
