using System.Collections.Generic;
using SlotGame.Core;
using SlotGame.Data;
using UnityEngine;
using UnityEngine.UI;

namespace SlotGame.UI
{
    // The Rules popup. Lists every symbol and what it pays.
    public class RulesView : MonoBehaviour
    {
        [SerializeField] private SlotMachineController machine;
        [SerializeField] private PopupPanel popup;
        [SerializeField] private PaytableRow rowPrefab;
        [SerializeField] private Transform rowContainer;
        [SerializeField] private Button[] openButtons; // one on the home screen, one in the game
        [SerializeField] private Button closeButton;

        // Hooks up the RULES buttons and the close button.
        private void Awake()
        {
            foreach (Button button in openButtons)
                button.onClick.AddListener(popup.Show);

            closeButton.onClick.AddListener(popup.Hide);
        }

        // Makes one row per symbol, highest payout first.
        private void Start()
        {
            // Built from the symbol assets, so the rules always show the real payouts
            // even after the numbers are changed in the Inspector.
            var sorted = new List<SymbolData>(machine.Symbols);
            sorted.Sort((a, b) => b.PayoutMultiplier.CompareTo(a.PayoutMultiplier));

            foreach (SymbolData symbol in sorted)
            {
                PaytableRow row = Instantiate(rowPrefab, rowContainer);
                row.Setup(symbol, GetDescription(symbol));
            }
        }

        // Text for one row. Wild and Bonus get an extra line explaining what they do.
        private string GetDescription(SymbolData symbol)
        {
            string pays = $"x3 pays <color=#FFD54A>{symbol.PayoutMultiplier}x bet</color>";

            switch (symbol.Type)
            {
                case SymbolType.Wild:
                    return $"<b>{symbol.DisplayName} (WILD)</b>  {pays}\n" +
                           $"<size=75%>Substitutes for {GetRegularSymbolNames()}</size>";

                case SymbolType.Bonus:
                    return $"<b>{symbol.DisplayName} (BONUS)</b>  {pays}\n" +
                           $"<size=75%>+ {machine.FreeSpinsPerBonus} FREE SPINS, all wins x{machine.FreeSpinPayoutMultiplier}</size>";

                default:
                    return $"<b>{symbol.DisplayName}</b>  {pays}";
            }
        }

        // Names of all Regular symbols, e.g. "Cherry, Bell, BAR".
        private string GetRegularSymbolNames()
        {
            var names = new List<string>();
            foreach (SymbolData symbol in machine.Symbols)
            {
                if (symbol.Type == SymbolType.Regular)
                    names.Add(symbol.DisplayName);
            }

            return string.Join(", ", names);
        }
    }
}
