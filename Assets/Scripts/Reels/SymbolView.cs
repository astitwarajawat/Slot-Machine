using System.Collections;
using SlotGame.Data;
using UnityEngine;
using UnityEngine.UI;

namespace SlotGame.Reels
{
    // One symbol cell on a reel. Shows the sprite and pulses when it's part of a win.
    public class SymbolView : MonoBehaviour
    {
        [SerializeField] private Image symbolImage;
        [SerializeField] private float pulseScale = 1.15f;
        [SerializeField] private float pulseDuration = 0.35f;

        private Coroutine highlightRoutine;

        public RectTransform RectTransform { get; private set; }

        // Caches the RectTransform so the reel doesn't have to cast it every frame.
        private void Awake()
        {
            RectTransform = (RectTransform)transform;
            symbolImage.preserveAspect = true;
        }

        // Shows the given symbol's sprite.
        public void SetSymbol(SymbolData symbol)
        {
            symbolImage.sprite = symbol.Sprite;
        }

        // Starts the win pulse.
        public void PlayHighlight()
        {
            StopHighlight();
            highlightRoutine = StartCoroutine(PulseRoutine());
        }

        // Stops the win pulse and resets the size.
        public void StopHighlight()
        {
            if (highlightRoutine != null)
                StopCoroutine(highlightRoutine);

            highlightRoutine = null;
            symbolImage.rectTransform.localScale = Vector3.one;
        }

        // Scales the symbol up and down until StopHighlight is called.
        private IEnumerator PulseRoutine()
        {
            while (true)
            {
                float t = Mathf.PingPong(Time.time / pulseDuration, 1f);
                float scale = Mathf.Lerp(1f, pulseScale, Mathf.SmoothStep(0f, 1f, t));
                symbolImage.rectTransform.localScale = new Vector3(scale, scale, 1f);
                yield return null;
            }
        }
    }
}
