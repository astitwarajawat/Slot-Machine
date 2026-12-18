using SlotGame.Core;
using SlotGame.Reels;
using UnityEngine;
using UnityEngine.UI;

namespace SlotGame.Audio
{
    // Plays the sound effects when things happen in the game.
    public class SlotAudio : MonoBehaviour
    {
        [SerializeField] private SlotMachineController machine;

        [Header("Sources")]
        [SerializeField] private AudioSource effectsSource;
        [SerializeField] private AudioSource loopSource;

        [Header("Clips")]
        [SerializeField] private AudioClip buttonClick;
        [SerializeField] private AudioClip leverPull;
        [SerializeField] private AudioClip spinLoop;
        [SerializeField] private AudioClip reelStop;
        [SerializeField] private AudioClip win;
        [SerializeField] private AudioClip bonusWin;
        [SerializeField] private AudioClip noWin;

        // Starts listening to the game events.
        private void OnEnable()
        {
            machine.SpinStarted += OnSpinStarted;
            machine.ReelStopped += OnReelStopped;
            machine.SpinCompleted += OnSpinCompleted;
        }

        // Stops listening to the game events.
        private void OnDisable()
        {
            machine.SpinStarted -= OnSpinStarted;
            machine.ReelStopped -= OnReelStopped;
            machine.SpinCompleted -= OnSpinCompleted;
        }

        // Adds the click sound to every button in the scene, including the ones in hidden popups,
        // so each button doesn't have to be set up by hand.
        private void Start()
        {
            foreach (Button button in FindObjectsByType<Button>(FindObjectsInactive.Include))
                button.onClick.AddListener(() => effectsSource.PlayOneShot(buttonClick));
        }

        // Lever sound, then the spinning loop.
        private void OnSpinStarted()
        {
            effectsSource.PlayOneShot(leverPull);

            loopSource.clip = spinLoop;
            loopSource.Play();
        }

        // Clunk when a reel stops.
        private void OnReelStopped(Reel reel)
        {
            effectsSource.PlayOneShot(reelStop);
        }

        // Stops the loop and plays the bonus, win or no-win sound.
        private void OnSpinCompleted(SpinOutcome outcome)
        {
            loopSource.Stop();

            if (outcome.FreeSpinsAwarded > 0)
                effectsSource.PlayOneShot(bonusWin);
            else if (outcome.IsWin)
                effectsSource.PlayOneShot(win);
            else
                effectsSource.PlayOneShot(noWin);
        }
    }
}
