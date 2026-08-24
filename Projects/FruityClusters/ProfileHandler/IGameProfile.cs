namespace FruityClusters.ProfileHandler
{
    public interface IGameProfile
    {
        public List<int>[] ReelStrips_BG1 { get; }
        public int[] MysteryWeights_BG1 { get; }
        public List<int>[] ReelStrips_BG2 { get; }
        public int[] MysteryWeights_BG2 { get; }
        public List<int>[] ReelStrips_BG3 { get; }
        public int[] MysteryWeights_BG3 { get; }
        public List<int>[] ReelStrips_FG1 { get; }
        public int[] MysteryWeights_FG1 { get; }
        public List<int>[] ReelStrips_FG2 { get; }
        public int[] MysteryWeights_FG2 { get; }
        public List<int>[] ReelStrips_FG3 { get; }
        public int[] MysteryWeights_FG3 { get; }
        public int[] BG_Profile_Weights { get; }
        public int[] FG_ReelSet_Weights_Normal { get; } 
        public int[] FG_ReelSet_Weights_Low_Wins { get; } 
        public int[] FG_ReelSet_Weights_High_Wins { get; }
    }
}
