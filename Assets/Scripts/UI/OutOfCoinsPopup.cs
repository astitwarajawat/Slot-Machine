using SlotGame.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SlotGame.UI
{
    // Popup that shows up when the player can't afford any bet, and offers free coins.
    public class OutOfCoinsPopup : MonoBehaviour
    {
        [SerializeField] private SlotMachineController machine;
        [SerializeField] private PopupPanel popup;
        [SerializeField] private Button yesButton;
        [SerializeField] private Button noButton;

        // Shows the popup when the machine says the player is out of coins, and hooks up YES / NO.
        private void Awake()
        {
            machine.OutOfCoins += popup.Show;
            yesButton.onClick.AddListener(OnYesClicked);
            noButton.onClick.AddListener(popup.Hide);
        }

        // Removes the listener.
        private void OnDestroy()
        {
            machine.OutOfCoins -= popup.Show;
        }

        // YES: refill the coins and close the popup.
        private void OnYesClicked()
        {
            machine.RefillCoins();
            popup.Hide();
        }
    }
}
