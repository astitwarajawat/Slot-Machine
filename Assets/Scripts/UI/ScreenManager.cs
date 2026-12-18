using SlotGame.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SlotGame.UI
{
    // Switches between the home screen and the game. Both use the same slot machine,
    // only the panel on the right (menu or game HUD) changes.
    public class ScreenManager : MonoBehaviour
    {
        [SerializeField] private SlotMachineController machine;
        [SerializeField] private GameObject homeScreen;
        [SerializeField] private GameObject gameHud;
        [SerializeField] private AttractMode attractMode;
        [SerializeField] private PopupPanel settingsPopup;

        [Header("Buttons")]
        [SerializeField] private Button playButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button settingsCloseButton;
        [SerializeField] private Button homeButton;

        // Hooks up the menu buttons.
        private void Awake()
        {
            playButton.onClick.AddListener(ShowGame);
            settingsButton.onClick.AddListener(settingsPopup.Show);
            settingsCloseButton.onClick.AddListener(settingsPopup.Hide);
            homeButton.onClick.AddListener(ShowHome);
        }

        // The game always opens on the home screen.
        private void Start()
        {
            ShowHome();
        }

        // Hides the game HUD, shows the menu and starts the demo spins.
        public void ShowHome()
        {
            // Leaving mid-spin or with free spins left would skip a payout, so it's not allowed.
            if (machine.IsSpinning || machine.FreeSpinsRemaining > 0)
                return;

            gameHud.SetActive(false);
            homeScreen.SetActive(true);
            attractMode.enabled = true;
        }

        // Stops the demo, hides the menu and shows the game HUD.
        public void ShowGame()
        {
            attractMode.enabled = false;
            homeScreen.SetActive(false);
            gameHud.SetActive(true);
        }
    }
}
