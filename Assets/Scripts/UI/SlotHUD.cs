using SlotGame.Core;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace SlotGame.UI
{
    // The game screen UI: coins, bet, win text, messages and the buttons.
    // Only shows things and passes clicks to the controller, no game rules in here.
    public class SlotHUD : MonoBehaviour
    {
        [SerializeField] private SlotMachineController machine;

        [Header("Texts")]
        [SerializeField] private TMP_Text balanceText;
        [SerializeField] private TMP_Text betText;
        [SerializeField] private TMP_Text winText;
        [SerializeField] private TMP_Text messageText;
        [SerializeField] private TMP_Text freeSpinsText;

        [Header("Buttons")]
        [SerializeField] private Button spinButton;
        [SerializeField] private Button betUpButton;
        [SerializeField] private Button betDownButton;
        [SerializeField] private Button homeButton;

        [SerializeField] private Animation winPopupAnimation;

        // Hooks up the buttons and starts listening to the game.
        private void OnEnable()
        {
            spinButton.onClick.AddListener(machine.Spin);
            betUpButton.onClick.AddListener(machine.IncreaseBet);
            betDownButton.onClick.AddListener(machine.DecreaseBet);

            machine.SpinStarted += OnSpinStarted;
            machine.SpinCompleted += OnSpinCompleted;
            machine.BetChanged += OnBetChanged;
            machine.FreeSpinsChanged += OnFreeSpinsChanged;
            machine.MessageRaised += ShowMessage;

            // The HUD is hidden on the home screen and misses updates while it's away,
            // so refresh everything each time it comes back.
            if (machine.Wallet != null)
                BindWallet();
        }

        // First time only: the wallet might not exist yet in the very first OnEnable.
        private void Start()
        {
            BindWallet();
        }

        // Listens to the coin balance and refreshes all the texts and buttons.
        private void BindWallet()
        {
            machine.Wallet.BalanceChanged -= OnBalanceChanged;
            machine.Wallet.BalanceChanged += OnBalanceChanged;

            OnBalanceChanged(machine.Wallet.Balance);
            OnBetChanged(machine.CurrentBet);
            OnFreeSpinsChanged(machine.FreeSpinsRemaining);
            SetControlsInteractable(!machine.IsSpinning && machine.FreeSpinsRemaining == 0);

            winText.text = "";
            ShowMessage("Press SPIN or Space to play!");
        }

        // Removes all the listeners.
        private void OnDisable()
        {
            spinButton.onClick.RemoveListener(machine.Spin);
            betUpButton.onClick.RemoveListener(machine.IncreaseBet);
            betDownButton.onClick.RemoveListener(machine.DecreaseBet);

            machine.SpinStarted -= OnSpinStarted;
            machine.SpinCompleted -= OnSpinCompleted;
            machine.BetChanged -= OnBetChanged;
            machine.FreeSpinsChanged -= OnFreeSpinsChanged;
            machine.MessageRaised -= ShowMessage;

            if (machine.Wallet != null)
                machine.Wallet.BalanceChanged -= OnBalanceChanged;
        }

        // Space bar spins too (not while a popup is open).
        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame && !PopupPanel.AnyOpen)
                machine.Spin();
        }

        // Clears the last win and locks the buttons while the reels spin.
        private void OnSpinStarted()
        {
            winText.text = "";
            ShowMessage(machine.IsFreeSpin ? "FREE SPIN!" : "Good luck!");
            SetControlsInteractable(false);
        }

        // Shows the result of the spin.
        private void OnSpinCompleted(SpinOutcome outcome)
        {
            // Keep the buttons locked while free spins are still playing.
            SetControlsInteractable(machine.FreeSpinsRemaining == 0);

            if (!outcome.IsWin)
            {
                ShowMessage("No win. Try again!");
                return;
            }

            winText.text = $"WIN : {outcome.Payout}";

            if (outcome.FreeSpinsAwarded > 0)
                ShowMessage($"BONUS! {outcome.FreeSpinsAwarded} free spins at x{machine.FreeSpinPayoutMultiplier}!");
            else
                ShowMessage($"Three {outcome.WinningSymbol.DisplayName}s!");

            winPopupAnimation.Play();
        }

        // Updates the coins text.
        private void OnBalanceChanged(int balance)
        {
            balanceText.text = $"COINS: {balance}";
        }

        // Updates the bet text.
        private void OnBetChanged(int bet)
        {
            betText.text = $"BET: {bet}";
        }

        // Shows the free spins counter only while there are free spins left.
        private void OnFreeSpinsChanged(int remaining)
        {
            freeSpinsText.gameObject.SetActive(remaining > 0);
            freeSpinsText.text = $"FREE SPINS: {remaining}";
        }

        // Shows a message on the machine's bottom panel.
        private void ShowMessage(string message)
        {
            messageText.text = message;
        }

        // Turns the game buttons on or off.
        private void SetControlsInteractable(bool interactable)
        {
            spinButton.interactable = interactable;
            betUpButton.interactable = interactable;
            betDownButton.interactable = interactable;
            homeButton.interactable = interactable;
        }
    }
}
