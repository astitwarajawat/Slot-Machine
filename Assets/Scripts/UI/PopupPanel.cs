using UnityEngine;

namespace SlotGame.UI
{
    // Opens and closes a popup, and keeps count of how many are open
    // so the Space key doesn't spin while one is on screen.
    public class PopupPanel : MonoBehaviour
    {
        [SerializeField] private Animation openAnimation;

        public static int OpenCount { get; private set; }
        public static bool AnyOpen => OpenCount > 0;

        // Resets the count when Play starts.
        // Domain reload is off in this project, so static values would otherwise carry over from the last play.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            OpenCount = 0;
        }

        // Shows the popup and plays its pop-in animation.
        public void Show()
        {
            gameObject.SetActive(true);
            openAnimation.Play();
        }

        // Hides the popup.
        public void Hide()
        {
            gameObject.SetActive(false);
        }

        // Counts the popup as open.
        private void OnEnable()
        {
            OpenCount++;
        }

        // Counts the popup as closed.
        private void OnDisable()
        {
            OpenCount--;
        }
    }
}
