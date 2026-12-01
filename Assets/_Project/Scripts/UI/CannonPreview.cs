using UnityEngine;
using UnityEngine.UI;

namespace MergeBlast
{
    public sealed class CannonPreview : MonoBehaviour
    {
        [SerializeField] private Image _body;
        [SerializeField] private Image _barrel;
        [SerializeField] private Image _core;
        [SerializeField] private Image _configuredVisual;
        [SerializeField] private Image[] _marks;
        [SerializeField] private Image[] _fallbackDetails;

        private Vector2 _fallbackMin;
        private Vector2 _fallbackMax;
        private bool _layoutCached;

        internal void Show(CannonLevelData level)
        {
            var rect = _configuredVisual.rectTransform;
            if (!_layoutCached)
            {
                _fallbackMin = rect.anchorMin;
                _fallbackMax = rect.anchorMax;
                _layoutCached = true;
            }

            var frames = level.LocalFiringFrames;
            if (frames.Length > 0)
            {
                var idle = frames[0];
                _configuredVisual.sprite = idle;
                float heightInPixels = idle.pixelsPerUnit * CraftPixArt.TurretHeight;
                float scale = ((RectTransform)transform).rect.width * .55f / heightInPixels;
                var opaqueCenter = idle.pivot - Vector2.up * (heightInPixels * .5f);
                rect.anchorMin = rect.anchorMax = Vector2.one * .5f;
                rect.sizeDelta = idle.rect.size * scale;
                rect.anchoredPosition = (idle.rect.size * .5f - opaqueCenter) * scale;
            }
            else
            {
                _configuredVisual.sprite = level.Visual;
                rect.anchorMin = _fallbackMin;
                rect.anchorMax = _fallbackMax;
                rect.offsetMin = rect.offsetMax = Vector2.zero;
            }
            bool custom = _configuredVisual.sprite != null;
            _configuredVisual.enabled = custom;
            _body.enabled = _barrel.enabled = _core.enabled = !custom;
            foreach (var detail in _fallbackDetails)
                detail.enabled = !custom;
            _body.color = CannonAppearance.BodyColorFor(level.Level);
            for (int i = 0; i < _marks.Length; i++)
                _marks[i].enabled = !custom && i < level.Level;
        }
    }
}
