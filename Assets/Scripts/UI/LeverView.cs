using System.Collections;
using SlotGame.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SlotGame.UI
{
    // The lever on the side of the machine. Can be clicked to spin, and moves down on every spin.
    public class LeverView : MonoBehaviour
    {
        [SerializeField] private SlotMachineController machine;
        [SerializeField] private Image leverImage;
        [SerializeField] private Sprite leverUpSprite;
        [SerializeField] private Sprite leverDownSprite;
        [SerializeField] private Button hitArea;
        [SerializeField] private float holdDownTime = 0.3f;

        // Listens for spins and makes the lever clickable.
        private void OnEnable()
        {
            // Uses SpinStarted instead of its own click, so the lever also moves
            // when the spin comes from the SPIN button or the Space key.
            machine.SpinStarted += Pull;
            hitArea.onClick.AddListener(machine.Spin);
        }

        // Removes the listeners.
        private void OnDisable()
        {
            machine.SpinStarted -= Pull;
            hitArea.onClick.RemoveListener(machine.Spin);
        }

        // Pulls the lever down and lets it come back up. Also used by the home screen demo.
        public void Pull()
        {
            StopAllCoroutines();
            StartCoroutine(PullRoutine());
        }

        // Shows the "down" sprite for a moment, then the "up" sprite again.
        private IEnumerator PullRoutine()
        {
            leverImage.sprite = leverDownSprite;
            yield return new WaitForSeconds(holdDownTime);
            leverImage.sprite = leverUpSprite;
        }
    }
}
