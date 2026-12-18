using System.Collections;
using SlotGame.Core;
using SlotGame.Reels;
using UnityEngine;

namespace SlotGame.UI
{
    // Demo spins on the home screen: pulls the lever and spins the reels over and over.
    // Only for show, no bet is taken and nothing is paid.
    public class AttractMode : MonoBehaviour
    {
        [SerializeField] private SlotMachineController machine;
        [SerializeField] private Reel[] reels;
        [SerializeField] private LeverView lever;

        [SerializeField] private float spinDuration = 0.8f;
        [SerializeField] private float delayBetweenReelStops = 0.3f;
        [SerializeField] private float pauseBetweenSpins = 2.5f;

        private WeightedSymbolPicker picker;
        private Coroutine demoLoop;

        // Starts the demo when the home screen turns this on.
        private void OnEnable()
        {
            demoLoop = StartCoroutine(DemoLoop());
        }

        // Stops the demo when the game starts.
        private void OnDisable()
        {
            // enabled = false does NOT stop a coroutine (only turning off the GameObject does),
            // so without this the demo would keep spinning the reels during the real game.
            if (demoLoop != null)
            {
                StopCoroutine(demoLoop);
                demoLoop = null;
            }

            // It might have been stopped mid-spin, so let any reel that's still moving come to rest.
            foreach (Reel reel in reels)
                reel.RequestStop(GetPicker().Pick());
        }

        // Pull lever, spin, stop the reels one by one, wait, repeat.
        private IEnumerator DemoLoop()
        {
            // Wait a frame so the controller's Awake has filled the reels first.
            yield return null;

            while (true)
            {
                lever.Pull();

                foreach (Reel reel in reels)
                    reel.StartSpin();

                yield return new WaitForSeconds(spinDuration);

                foreach (Reel reel in reels)
                {
                    reel.RequestStop(GetPicker().Pick());
                    yield return new WaitForSeconds(delayBetweenReelStops);
                }

                yield return new WaitUntil(AllReelsStopped);
                yield return new WaitForSeconds(pauseBetweenSpins);
            }
        }

        // True when no reel is moving.
        private bool AllReelsStopped()
        {
            foreach (Reel reel in reels)
            {
                if (reel.IsSpinning)
                    return false;
            }

            return true;
        }

        // Creates the random picker the first time it's needed.
        private WeightedSymbolPicker GetPicker()
        {
            if (picker == null)
                picker = new WeightedSymbolPicker(machine.Symbols, new SystemRandomProvider());

            return picker;
        }
    }
}
