using FruityClusters.Round;

namespace FruityClusters.FreeSpins
{
    public class FreeSpinsResult:RoundResult
    {
        public bool isRetrigger { get; set; }
        public int SpinsAwarded { get; set; }
        public int SpinsAdded { get; set; }
        public int RetriggerCount { get; set; }

    }
}
