using UnityEngine;

namespace MergeBlast
{
    public sealed class CannonAppearance : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _body;
        [SerializeField] private SpriteRenderer _barrel;
        [SerializeField] private SpriteRenderer _accent;
        [SerializeField] private SpriteRenderer _configuredVisual;

        private SpriteRenderer[] _marks;

        internal void Show(CannonLevelData level)
        {
            bool custom = level.Visual != null;
            _configuredVisual.sprite = level.Visual;
            _configuredVisual.enabled = custom;
            _body.enabled = _barrel.enabled = _accent.enabled = !custom;
            if (!custom && _marks == null)
                CreateMarks();

            if (_marks == null)
                return;
            _body.color = Color.Lerp(new Color32(30, 147, 184, 255), new Color32(136, 94, 247, 255),
                Mathf.Clamp01((level.Level - 1) / 9f));
            for (int i = 0; i < _marks.Length; i++)
                _marks[i].enabled = !custom && i < level.Level;
        }

        private void CreateMarks()
        {
            _marks = new SpriteRenderer[10];
            for (int i = 0; i < _marks.Length; i++)
            {
                var mark = new GameObject("Level mark").AddComponent<SpriteRenderer>();
                mark.transform.SetParent(transform, false);
                mark.transform.localPosition = new Vector3((i - 4.5f) * 0.045f, 0.018f, 0f);
                mark.transform.localScale = new Vector3(0.028f, 0.07f, 1f);
                mark.sprite = _accent.sprite;
                mark.sharedMaterial = _accent.sharedMaterial;
                mark.sortingOrder = _accent.sortingOrder + 1;
                mark.color = new Color32(181, 250, 255, 255);
                _marks[i] = mark;
            }
        }
    }
}
