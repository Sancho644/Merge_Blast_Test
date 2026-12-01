using UnityEngine;
using UnityEngine.UI;

namespace MergeBlast
{
    public sealed class ArcadeUi : MonoBehaviour
    {
        [SerializeField] private Image[] _currencyIcons;
        [SerializeField] private CannonPreview _startCannon;

        private void Awake()
        {
            var coin = CraftPixArt.Money;
            if (!coin)
                return;
            foreach (var icon in _currencyIcons)
                UseLocalCoin(icon, coin);
        }

        private static void UseLocalCoin(Image image, Sprite coin)
        {
            image.sprite = coin;
            image.color = Color.white;
            image.preserveAspect = true;
        }

        internal void ShowStart(CannonLevelData cannon) => _startCannon.Show(cannon);

    }
}
