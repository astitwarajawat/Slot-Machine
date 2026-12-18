using UnityEngine;

namespace SlotGame.Data
{
    public enum SymbolType
    {
        Regular,
        Wild,   // counts as any Regular symbol
        Bonus   // 3 of these give free spins
    }

    // One reel symbol. Made as a ScriptableObject so odds and payouts can be
    // changed from the Inspector without touching the code.
    [CreateAssetMenu(fileName = "Symbol", menuName = "Slot Game/Symbol")]
    public class SymbolData : ScriptableObject
    {
        [SerializeField] private string displayName = "Symbol";
        [SerializeField] private Sprite sprite;
        [SerializeField] private SymbolType type = SymbolType.Regular;

        [Tooltip("How often this symbol lands compared to the others. Higher = more common.")]
        [SerializeField, Min(1)] private int weight = 10;

        [Tooltip("Bet is multiplied by this when all 3 reels show this symbol.")]
        [SerializeField, Min(0)] private int payoutMultiplier = 5;

        public string DisplayName => displayName;
        public Sprite Sprite => sprite;
        public SymbolType Type => type;
        public int Weight => weight;
        public int PayoutMultiplier => payoutMultiplier;
    }
}
