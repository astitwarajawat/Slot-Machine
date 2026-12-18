using System.Collections.Generic;
using SlotGame.Data;

namespace SlotGame.Core
{
    // Picks a random symbol, where symbols with a bigger weight come up more often.
    public class WeightedSymbolPicker
    {
        private readonly IReadOnlyList<SymbolData> symbols;
        private readonly IRandomProvider random;
        private readonly int totalWeight;

        // Stores the symbols and adds up all their weights once.
        public WeightedSymbolPicker(IReadOnlyList<SymbolData> symbols, IRandomProvider random)
        {
            this.symbols = symbols;
            this.random = random;

            foreach (SymbolData symbol in symbols)
                totalWeight += symbol.Weight;
        }

        // Returns one random symbol based on the weights.
        public SymbolData Pick()
        {
            // Every symbol gets a range of numbers as big as its weight.
            // e.g. Cherry 36, Bell 26 -> a roll of 0-35 is Cherry, 36-61 is Bell, and so on.
            // Rare symbols get small ranges, that's what keeps the big payouts rare.
            int roll = random.Next(totalWeight);

            foreach (SymbolData symbol in symbols)
            {
                if (roll < symbol.Weight)
                    return symbol;

                roll -= symbol.Weight;
            }

            return symbols[symbols.Count - 1];
        }
    }
}
