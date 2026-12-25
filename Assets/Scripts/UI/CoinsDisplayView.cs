using TMPro;
using ToyRepairShop.Managers;
using UnityEngine;

namespace ToyRepairShop.UI
{
    /// <summary>
    /// Coin counter shown in the Workshop's top bar. The total is persisted
    /// through SaveManager, which only exists when the game starts from the
    /// Bootstrap scene; otherwise the total lasts for the session.
    /// </summary>
    public sealed class CoinsDisplayView : MonoBehaviour
    {
        private const string CoinsSaveKey = "coins";

        [SerializeField] private TMP_Text _coinsText;

        private int _coins;

        private void Awake()
        {
            _coins = SaveManager.Instance?.LoadInt(CoinsSaveKey) ?? 0;
            Refresh();
        }

        public int Coins => _coins;

        /// <summary>Adds to the coin total, saves it and refreshes the display.</summary>
        public void AddCoins(int amount)
        {
            _coins += amount;
            SaveManager.Instance?.SaveInt(CoinsSaveKey, _coins);
            SaveManager.Instance?.Save();
            Refresh();
        }

        private void Refresh()
        {
            if (_coinsText != null)
            {
                _coinsText.text = _coins.ToString();
            }
        }
    }
}
