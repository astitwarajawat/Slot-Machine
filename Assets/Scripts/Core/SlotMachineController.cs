using System;
using System.Collections;
using System.Collections.Generic;
using SlotGame.Data;
using SlotGame.Reels;
using UnityEngine;

namespace SlotGame.Core
{
    // Main game logic: takes the bet, picks the result, spins the reels and pays out.
    // It doesn't touch the UI directly, it just fires events that the UI listens to.
    public class SlotMachineController : MonoBehaviour
    {
        [Header("Setup")]
        [SerializeField] private Reel[] reels;
        [SerializeField] private SymbolData[] symbols;

        [Header("Economy")]
        [SerializeField] private int startingBalance = 1000;
        [SerializeField] private int[] betOptions = { 10, 20, 50, 100 };

        [Header("Timing")]
        [SerializeField] private float minimumSpinTime = 0.6f;
        [SerializeField] private float delayBetweenReelStops = 0.35f;
        [SerializeField] private float delayBetweenFreeSpins = 1.0f;

        [Header("Free Spins Bonus")]
        [SerializeField] private int freeSpinsPerBonus = 5;
        [SerializeField] private int freeSpinPayoutMultiplier = 2;

        public event Action SpinStarted;
        public event Action<Reel> ReelStopped;
        public event Action<SpinOutcome> SpinCompleted;
        public event Action<int> BetChanged;
        public event Action<int> FreeSpinsChanged;
        public event Action<string> MessageRaised;
        public event Action OutOfCoins;

        private WeightedSymbolPicker picker;
        private WinEvaluator evaluator;
        private int betIndex;
        private int freeSpinsRemaining;
        private int reelsStillSpinning;

        public Wallet Wallet { get; private set; }
        public bool IsSpinning { get; private set; }
        public bool IsFreeSpin { get; private set; }
        public int CurrentBet => betOptions[betIndex];
        public int FreeSpinsRemaining => freeSpinsRemaining;
        public int FreeSpinsPerBonus => freeSpinsPerBonus;
        public int FreeSpinPayoutMultiplier => freeSpinPayoutMultiplier;
        public IReadOnlyList<SymbolData> Symbols => symbols;

        // Sets up the random picker, win checker and wallet, and fills the reels with symbols.
        private void Awake()
        {
            picker = new WeightedSymbolPicker(symbols, new SystemRandomProvider());
            evaluator = new WinEvaluator(freeSpinsPerBonus);
            Wallet = new Wallet(startingBalance);

            foreach (Reel reel in reels)
            {
                reel.Initialize(picker);
                reel.Stopped += OnReelStopped;
            }
        }

        // Unsubscribes from the reels when the object is destroyed.
        private void OnDestroy()
        {
            foreach (Reel reel in reels)
                reel.Stopped -= OnReelStopped;
        }

        // Called by the bet up arrow.
        public void IncreaseBet()
        {
            ChangeBet(1);
        }

        // Called by the bet down arrow.
        public void DecreaseBet()
        {
            ChangeBet(-1);
        }

        // Moves to the next/previous bet in the list.
        private void ChangeBet(int direction)
        {
            // Free spins pay at the bet they were won with, so the bet is locked until they're used.
            if (IsSpinning || freeSpinsRemaining > 0)
                return;

            betIndex = Mathf.Clamp(betIndex + direction, 0, betOptions.Length - 1);
            BetChanged?.Invoke(CurrentBet);
        }

        // Called by the Spin button, the lever and the Space key. Takes the bet and starts a spin.
        public void Spin()
        {
            // The home screen demo might still be stopping its reels when the player starts.
            // Spinning now could make a reel land on the demo's symbol instead of our result.
            if (IsSpinning || AnyReelSpinning())
                return;

            IsFreeSpin = freeSpinsRemaining > 0;

            if (IsFreeSpin)
            {
                freeSpinsRemaining--;
                FreeSpinsChanged?.Invoke(freeSpinsRemaining);
            }
            else if (!Wallet.TryDebit(CurrentBet))
            {
                // Can still afford a smaller bet -> just show a hint. Can't afford anything -> offer a refill.
                if (Wallet.CanAfford(betOptions[0]))
                    MessageRaised?.Invoke("Not enough coins! Lower your bet.");
                else
                    OutOfCoins?.Invoke();
                return;
            }

            StartCoroutine(SpinRoutine());
        }

        // Called from the "out of coins" popup. Tops the coins back up to the starting amount.
        public void RefillCoins()
        {
            if (Wallet.Balance < startingBalance)
                Wallet.Credit(startingBalance - Wallet.Balance);

            MessageRaised?.Invoke("Coins refilled. Good luck!");
        }

        // Runs one full spin: start reels, stop them one by one, then check the result.
        private IEnumerator SpinRoutine()
        {
            IsSpinning = true;
            SpinStarted?.Invoke();

            foreach (Reel reel in reels)
                reel.PaylineView.StopHighlight();

            // The result is picked here, before the reels stop, like a real slot machine.
            // The reel animation just shows it. Each reel is rolled on its own.
            var results = new SymbolData[reels.Length];
            for (int i = 0; i < reels.Length; i++)
                results[i] = picker.Pick();

            reelsStillSpinning = reels.Length;
            foreach (Reel reel in reels)
                reel.StartSpin();

            yield return new WaitForSeconds(minimumSpinTime);

            // Stop the reels one at a time, left to right.
            for (int i = 0; i < reels.Length; i++)
            {
                reels[i].RequestStop(results[i]);
                yield return new WaitForSeconds(delayBetweenReelStops);
            }

            // Reels take a moment to slow down and bounce, so wait until all of them are done.
            yield return new WaitUntil(() => reelsStillSpinning == 0);

            int multiplier = IsFreeSpin ? freeSpinPayoutMultiplier : 1;
            SpinOutcome outcome = evaluator.Evaluate(results, CurrentBet, multiplier);
            ApplyOutcome(outcome);

            IsSpinning = false;
            SpinCompleted?.Invoke(outcome);

            // Free spins play by themselves.
            if (freeSpinsRemaining > 0)
            {
                yield return new WaitForSeconds(delayBetweenFreeSpins);
                Spin();
            }
        }

        // Pays the win, highlights the winning symbols and adds any free spins.
        private void ApplyOutcome(SpinOutcome outcome)
        {
            if (!outcome.IsWin)
                return;

            Wallet.Credit(outcome.Payout);

            foreach (Reel reel in reels)
                reel.PaylineView.PlayHighlight();

            if (outcome.FreeSpinsAwarded > 0)
            {
                freeSpinsRemaining += outcome.FreeSpinsAwarded;
                FreeSpinsChanged?.Invoke(freeSpinsRemaining);
            }
        }

        // True if any reel is still moving.
        private bool AnyReelSpinning()
        {
            foreach (Reel reel in reels)
            {
                if (reel.IsSpinning)
                    return true;
            }

            return false;
        }

        // Called by each reel when it has fully stopped.
        private void OnReelStopped(Reel reel)
        {
            // Reels also stop during the home screen demo, only count the ones from a real spin.
            if (!IsSpinning)
                return;

            reelsStillSpinning--;
            ReelStopped?.Invoke(reel);
        }
    }
}
