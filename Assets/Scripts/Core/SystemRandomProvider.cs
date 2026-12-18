using System;

namespace SlotGame.Core
{
    // Random number source used by the game.
    public class SystemRandomProvider : IRandomProvider
    {
        private readonly Random random;

        // Creates the generator.
        // Using our own System.Random instead of UnityEngine.Random because Unity's one is shared
        // by every script, so other code calling it would change our results.
        // Seeded with a Guid so two generators made at the same time don't give the same numbers.
        public SystemRandomProvider()
        {
            random = new Random(Guid.NewGuid().GetHashCode());
        }

        // Returns a random number from 0 up to (but not including) maxExclusive.
        public int Next(int maxExclusive)
        {
            return random.Next(maxExclusive);
        }
    }
}
