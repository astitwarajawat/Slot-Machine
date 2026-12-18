namespace SlotGame.Core
{
    // Anything that can give a random number. The game only talks to this interface,
    // so the random source can be replaced later (e.g. a fixed seed for testing).
    public interface IRandomProvider
    {
        // Returns a random number from 0 up to (but not including) maxExclusive.
        int Next(int maxExclusive);
    }
}
