using System;

namespace SlotGame.Core
{
    // Keeps track of the player's coins.
    public class Wallet
    {
        public int Balance { get; private set; }

        public event Action<int> BalanceChanged;

        // Starts the wallet with the given amount of coins.
        public Wallet(int startingBalance)
        {
            Balance = startingBalance;
        }

        // True if the player has at least this many coins.
        public bool CanAfford(int amount)
        {
            return amount <= Balance;
        }

        // Takes coins out if the player has enough. Returns false if they don't.
        public bool TryDebit(int amount)
        {
            if (!CanAfford(amount))
                return false;

            Balance -= amount;
            BalanceChanged?.Invoke(Balance);
            return true;
        }

        // Adds coins (winnings or a refill).
        public void Credit(int amount)
        {
            if (amount <= 0)
                return;

            Balance += amount;
            BalanceChanged?.Invoke(Balance);
        }
    }
}
