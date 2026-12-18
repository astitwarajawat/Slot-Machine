using System.Collections.Generic;
using SlotGame.Data;

namespace SlotGame.Core
{
    // Checks the 3 symbols on the payline and works out the payout.
    //
    // Rules:
    //  - All 3 reels show the same Regular symbol -> bet x that symbol's multiplier
    //  - Wild counts as any Regular symbol        -> Bell, Wild, Bell pays as 3 Bells
    //  - 3 Wilds                                  -> bet x Wild multiplier (top prize)
    //  - 3 Bonus                                  -> bet x Bonus multiplier + free spins
    //    (Wild does not count as Bonus, so the free spins stay rare)
    public class WinEvaluator
    {
        private readonly int freeSpinsPerBonus;

        // Stores how many free spins the Bonus symbol gives.
        public WinEvaluator(int freeSpinsPerBonus)
        {
            this.freeSpinsPerBonus = freeSpinsPerBonus;
        }

        // Returns the result for the given payline symbols, bet and multiplier (x2 during free spins).
        public SpinOutcome Evaluate(IReadOnlyList<SymbolData> payline, int bet, int payoutMultiplier)
        {
            SymbolData winningSymbol = FindWinningSymbol(payline);

            if (winningSymbol == null)
                return new SpinOutcome(null, 0, 0);

            int payout = bet * winningSymbol.PayoutMultiplier * payoutMultiplier;
            int freeSpins = winningSymbol.Type == SymbolType.Bonus ? freeSpinsPerBonus : 0;

            return new SpinOutcome(winningSymbol, payout, freeSpins);
        }

        // Returns the symbol the whole line matches (counting Wilds), or null if it's not a win.
        private SymbolData FindWinningSymbol(IReadOnlyList<SymbolData> payline)
        {
            // The first symbol that isn't Wild decides what the rest of the line has to be.
            SymbolData target = null;
            foreach (SymbolData symbol in payline)
            {
                if (symbol.Type != SymbolType.Wild)
                {
                    target = symbol;
                    break;
                }
            }

            // All 3 were Wild.
            if (target == null)
                return payline[0];

            foreach (SymbolData symbol in payline)
            {
                bool matches = symbol == target;
                bool wildSubstitutes = symbol.Type == SymbolType.Wild && target.Type == SymbolType.Regular;

                if (!matches && !wildSubstitutes)
                    return null;
            }

            return target;
        }
    }
}
