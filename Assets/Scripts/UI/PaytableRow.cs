using SlotGame.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SlotGame.UI
{
    // One line in the Rules popup: a symbol icon and what it pays.
    public class PaytableRow : MonoBehaviour
    {
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text label;

        // Fills the row with the symbol's sprite and description.
        public void Setup(SymbolData symbol, string description)
        {
            icon.sprite = symbol.Sprite;
            label.text = description;
        }
    }
}
