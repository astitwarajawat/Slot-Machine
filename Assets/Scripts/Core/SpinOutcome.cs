using SlotGame.Data;

namespace SlotGame.Core
{
    // Result of one spin: what won, how much it paid and how many free spins it gave.
    public class SpinOutcome
    {
        public SymbolData WinningSymbol { get; }
        public int Payout { get; }
        public int FreeSpinsAwarded { get; }

        public bool IsWin => Payout > 0 || FreeSpinsAwarded > 0;

        // Saves the result values.
        public SpinOutcome(SymbolData winningSymbol, int payout, int freeSpinsAwarded)
        {
            WinningSymbol = winningSymbol;
            Payout = payout;
            FreeSpinsAwarded = freeSpinsAwarded;
        }
    }
}
