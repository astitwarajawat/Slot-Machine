using System;
using System.Collections;
using System.Collections.Generic;
using SlotGame.Core;
using SlotGame.Data;
using UnityEngine;

namespace SlotGame.Reels
{
    // One spinning reel.
    //
    // How it works: the reel has (visibleRows + 2) symbol cells stacked on top of each other,
    // one hidden above the mask and one hidden below it. The strip moves down, and every time
    // it has moved one full cell, the bottom cell (now out of view) is moved back to the top
    // with a new symbol. So a few images look like an endless reel.
    public class Reel : MonoBehaviour
    {
        private enum ReelState { Idle, Accelerating, Spinning, Stopping, Bouncing }

        [SerializeField] private RectTransform strip;
        [SerializeField] private SymbolView symbolViewPrefab;

        [Header("Layout")]
        [SerializeField] private int visibleRows = 3;
        [SerializeField] private float symbolHeight = 200f;

        [Header("Motion")]
        [SerializeField] private float maxSpeed = 3000f;
        [SerializeField] private float accelerationTime = 0.25f;
        [SerializeField] private int stopDistanceInSymbols = 4;
        [SerializeField] private float bounceDistance = 30f;
        [SerializeField] private float bounceDuration = 0.25f;

        public event Action<Reel> Stopped;

        private readonly Queue<SymbolData> incomingSymbols = new Queue<SymbolData>();
        private SymbolView[] cells; // top to bottom
        private WeightedSymbolPicker picker;
        private ReelState state = ReelState.Idle;

        private float scrollOffset; // how far the strip has moved since the last cell shift (0 to symbolHeight)
        private float currentSpeed;
        private SymbolData pendingTarget;

        private float stopDistance;
        private float stopDuration;
        private float stopElapsed;
        private float stopTravelled;
        private int shiftsRemaining;

        // Index 0 is the hidden top cell, so the middle visible row is one further down.
        private int PaylineIndex => 1 + visibleRows / 2;

        public bool IsSpinning => state != ReelState.Idle;
        public SymbolView PaylineView => cells[PaylineIndex];

        // Creates the symbol cells and fills them with random symbols. Called once by the controller.
        public void Initialize(WeightedSymbolPicker symbolPicker)
        {
            picker = symbolPicker;
            cells = new SymbolView[visibleRows + 2];

            for (int i = 0; i < cells.Length; i++)
            {
                cells[i] = Instantiate(symbolViewPrefab, strip);
                cells[i].SetSymbol(picker.Pick());
            }

            LayoutCells();
        }

        // Starts the reel spinning (it speeds up first).
        public void StartSpin()
        {
            if (state != ReelState.Idle)
                return;

            pendingTarget = null;
            incomingSymbols.Clear();
            currentSpeed = 0f;
            state = ReelState.Accelerating;
        }

        // Tells the reel to stop with this symbol on the payline.
        public void RequestStop(SymbolData target)
        {
            // If it's still speeding up, it starts stopping once it reaches full speed (see Update).
            if (state == ReelState.Accelerating || state == ReelState.Spinning)
                pendingTarget = target;
        }

        // Moves the reel every frame depending on what it's doing.
        private void Update()
        {
            switch (state)
            {
                case ReelState.Accelerating:
                    currentSpeed = Mathf.MoveTowards(currentSpeed, maxSpeed, maxSpeed / accelerationTime * Time.deltaTime);
                    Scroll(currentSpeed * Time.deltaTime);
                    if (currentSpeed >= maxSpeed)
                        state = ReelState.Spinning;
                    break;

                case ReelState.Spinning:
                    Scroll(maxSpeed * Time.deltaTime);
                    if (pendingTarget != null)
                        BeginStopping();
                    break;

                case ReelState.Stopping:
                    UpdateStopping();
                    break;
            }
        }

        // Plans the stop so the target symbol lands exactly on the payline.
        //
        // We decide how many more cell shifts the reel will make and put the target in the queue
        // so it's the one that reaches the payline on the last shift. A symbol added on shift j
        // ends up at index (shifts - j), so the target goes in at shift (shifts - PaylineIndex).
        // Everything else in the queue is just random filler.
        private void BeginStopping()
        {
            int shifts = Mathf.Max(stopDistanceInSymbols, PaylineIndex + 1);

            incomingSymbols.Clear();
            for (int j = 1; j <= shifts; j++)
                incomingSymbols.Enqueue(j == shifts - PaylineIndex ? pendingTarget : picker.Pick());

            shiftsRemaining = shifts;
            stopDistance = shifts * symbolHeight - scrollOffset;

            // The slow-down uses ease-out cubic: f(t) = 1 - (1 - t)^3, which starts with a slope of 3.
            // Setting duration = 3 * distance / maxSpeed makes it start slowing down at the exact
            // speed it was spinning at, so there's no jerk when it switches to stopping.
            stopDuration = 3f * stopDistance / maxSpeed;
            stopElapsed = 0f;
            stopTravelled = 0f;
            pendingTarget = null;
            state = ReelState.Stopping;
        }

        // Slows the reel down a bit more each frame until it reaches the stop point.
        private void UpdateStopping()
        {
            stopElapsed += Time.deltaTime;
            float t = Mathf.Clamp01(stopElapsed / stopDuration);
            float travelled = stopDistance * EaseOutCubic(t);

            Scroll(travelled - stopTravelled);
            stopTravelled = travelled;

            if (t >= 1f)
                FinishStopping();
        }

        // Snaps the reel into place and starts the small bounce.
        private void FinishStopping()
        {
            // Float rounding can leave the reel just short of its last shift.
            // Do any missing shifts and snap to the grid so the target is exactly on the payline.
            while (shiftsRemaining > 0)
                ShiftCells();

            scrollOffset = 0f;
            LayoutCells();

            state = ReelState.Bouncing;
            StartCoroutine(BounceRoutine());
        }

        // Small overshoot and settle after stopping, like a real reel. Fires Stopped when done.
        private IEnumerator BounceRoutine()
        {
            Vector2 restPosition = strip.anchoredPosition;
            float elapsed = 0f;

            while (elapsed < bounceDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / bounceDuration);

                // sin goes 0 -> 1 -> 0 over half a turn: dips down, then comes back.
                float offset = Mathf.Sin(t * Mathf.PI) * bounceDistance;
                strip.anchoredPosition = restPosition + Vector2.down * offset;
                yield return null;
            }

            strip.anchoredPosition = restPosition;
            state = ReelState.Idle;
            Stopped?.Invoke(this);
        }

        // Moves the strip down by the given distance, recycling cells as they go out of view.
        private void Scroll(float distance)
        {
            scrollOffset += distance;

            // A lag spike can move it more than one cell in a single frame, so "while" not "if".
            while (scrollOffset >= symbolHeight)
            {
                scrollOffset -= symbolHeight;
                ShiftCells();
            }

            LayoutCells();
        }

        // Moves the bottom cell to the top and gives it the next symbol.
        private void ShiftCells()
        {
            SymbolView recycled = cells[cells.Length - 1];
            for (int i = cells.Length - 1; i > 0; i--)
                cells[i] = cells[i - 1];
            cells[0] = recycled;

            recycled.SetSymbol(incomingSymbols.Count > 0 ? incomingSymbols.Dequeue() : picker.Pick());

            if (state == ReelState.Stopping)
                shiftsRemaining--;
        }

        // Places every cell at its y position. The payline cell is at y = 0 when the reel is at rest.
        private void LayoutCells()
        {
            for (int i = 0; i < cells.Length; i++)
            {
                float y = (PaylineIndex - i) * symbolHeight - scrollOffset;
                cells[i].RectTransform.anchoredPosition = new Vector2(0f, y);
            }
        }

        // Fast at the start, slow at the end. t goes from 0 to 1.
        private static float EaseOutCubic(float t)
        {
            float inverse = 1f - t;
            return 1f - inverse * inverse * inverse;
        }
    }
}
