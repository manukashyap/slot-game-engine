using FruityClusters.ConfigHandler;
using static FruityClusters.ConfigHandler.GameConfig;

namespace FruityClusters.ProfileHandler
{
    public class BaseBetProfiles:IGameProfile
    {

        GameConfig config = new GameConfig();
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
        public int[] BG_Profile_Weights { get; } = { 1, 1, 1 };
        public int[] FG_ReelSet_Weights_Normal { get; } = { 10, 13, 0 };
        public int[] FG_ReelSet_Weights_Low_Wins { get; } = { 0, 0, 1 };
        public int[] FG_ReelSet_Weights_High_Wins { get; } = { 0, 1, 0 };

        public BaseBetProfiles()
        {
            ReelStrips_BG1 = new List<int>[config.NumReels];
            MysteryWeights_BG1 = new int[] { 1, 1, 1, 1, 1, 1, 1, 1 };
            ReelStrips_BG2 = new List<int>[config.NumReels];
            MysteryWeights_BG2 = new int[] { 1, 1, 1, 1, 1, 1, 1, 1 };
            ReelStrips_BG3 = new List<int>[config.NumReels];
            MysteryWeights_BG3 = new int[] { 1, 1, 1, 1, 1, 1, 1, 1 };
            ReelStrips_FG1 = new List<int>[config.NumReels];
            MysteryWeights_FG1 = new int[] { 1, 1, 1, 1, 1, 1, 1, 1 };
            ReelStrips_FG2 = new List<int>[config.NumReels];
            MysteryWeights_FG2 = new int[] { 1, 1, 1, 1, 1, 1, 1, 1 };
            ReelStrips_FG3 = new List<int>[config.NumReels];
            MysteryWeights_FG3 = new int[] { 1, 1, 1, 1, 1, 1, 1, 1 };

            for (int i = 0; i < config.NumReels; i++)
            {
                ReelStrips_BG1[i] = new List<int>();
                ReelStrips_BG2[i] = new List<int>();
                ReelStrips_BG3[i] = new List<int>();
                ReelStrips_FG1[i] = new List<int>();
                ReelStrips_FG2[i] = new List<int>();
                ReelStrips_FG3[i] = new List<int>();
            }

            InitReelStrips_BG1();
            InitReelStrips_BG2();
            InitReelStrips_BG3();
            InitReelStrips_FG1();
            InitReelStrips_FG2();
            InitReelStrips_FG3();
        }
        private void InitReelStrips_BG1()
        {
            int WILD = (int)Symbols.WD;
            int H1 = (int)Symbols.H1;
            int H2 = (int)Symbols.H2;
            int H3 = (int)Symbols.H3;
            int H4 = (int)Symbols.H4;
            int L1 = (int)Symbols.L1;
            int L2 = (int)Symbols.L2;
            int L3 = (int)Symbols.L3;
            int L4 = (int)Symbols.L4;
            int SC = (int)Symbols.SC;
            int MS = (int)Symbols.MS;

            ReelStrips_BG1[0].AddRange(new[] { L2, H3, L3, SC, L2, H2, H2, H2, H1, H1, L1, L1, L3, H1, L1, H3, L2, H4, L2, H2, H2, H2, H1, MS, MS, MS, L2, H1, SC, L2, L4, L4, L4, MS, MS, MS, L1, L2, H3, H1, L3, L1, H4, H4, H1, H1, H1, H4, L2, L3, MS, MS, MS, L4, L4, L3, L1, L1, L1, H3, H3, H3, H2, SC, L2, MS, MS, MS, L4, H4, SC, L3, L2, L2, L4, MS, MS, H4, L1, L1, L2, H3, H3, H4, L3, L1, H4, H4, SC, L3, H2, H4, L2, L3, H2, H1, L4, L4, L4, L3, L1, L1, L1, H3, H3, L1, H2, SC, H4, H4, H1, H3, H2, H4, L2, L3, H2, H1, L4, L4, L4, L3, L2, L1, L1, H3, H3, H2, L3, H4, H4, H4, L3, L3, L4, L4, L3, L3, L3, L4, L4, L4 });
            ReelStrips_BG1[1].AddRange(new[] { L4, H3, H3, H2, SC, H2, H3, L1, H3, H1, L2, MS, MS, L4, L2, L2, L2, H3, L1, H3, H3, L3, H1, MS, MS, MS, H4, H3, H4, H1, L1, L4, L3, MS, MS, MS, H3, L4, L2, L1, L4, L1, L4, L4, L3, L3, H1, H2, H2, H3, MS, MS, MS, H1, H4, L2, L4, H2, H1, H4, H2, H4, H3, H1, L4, MS, MS, MS, L1, H2, H2, L4, L2, H2, SC, MS, MS, H2, H3, H4, H3, L2, L3, H2, SC, L4, L1, L4, H2, L2, H4, H4, H3, L2, L3, L4, H3, L2, L4, L4, H4, SC, H2, L4, L4, H3, L1, H1, H2, H4, H2, H4, L4, L2, SC, H4, H1, H4, H1, H1, H2, L3, H4, H1, H2, L1, L4, H2, L3, H2, SC, H3, H4, H3, L3, H4, H1, H3, L2, L1, H4, H2 });
            ReelStrips_BG1[2].AddRange(new[] { L1, H2, H1, L1, L4, H1, H1, L1, H2, L4, L3, MS, MS, L3, SC, H3, H3, H4, H1, L1, H1, H2, MS, MS, MS, SC, H4, L3, L3, L2, H4, H1, L2, MS, MS, MS, L2, H3, L1, SC, H4, L3, L2, H2, H4, H2, SC, H4, L2, L4, MS, MS, MS, L2, H2, L2, H4, H3, L1, L4, L3, H3, L1, H2, L3, MS, MS, MS, L4, L1, H1, H4, L2, L3, L1, MS, MS, L4, L3, L4, L4, L3, L3, L4, L4, L1, L2, L4, H3, L4, L4, L2, L3, L1, L4, H4, L4, L3, H3, H2, L2, L4, H2, L4, L1, L1, H4, L2, L3, L4, L3, L3, L2, L4, H4, L2, H1, L4, L3, L4, L2, L4, H3, SC, H4, L1, H3, L3, L3, H3, L2, L2, L1, H3, SC, H4, L1, L1, L2, H4, H3, H3 });
            ReelStrips_BG1[3].AddRange(new[] { H2, L1, L4, L2, H4, L1, L1, L1, H4, L2, L4, MS, MS, L1, H3, H2, H2, H4, L4, H2, L3, H3, SC, MS, MS, MS, H2, H4, L4, L3, L4, L4, H4, MS, MS, MS, L4, L2, L1, L2, L1, H1, H1, L2, L2, H2, SC, H4, L4, L3, MS, MS, MS, L2, H4, L2, L2, L4, H3, L4, H1, SC, L2, L4, H3, MS, MS, MS, L3, L1, L4, L4, L1, L1, L2, MS, MS, H3, L4, H2, H3, L3, H4, H3, SC, L4, L4, H4, L4, H2, H3, L3, H3, L2, L4, H1, H2, L1, L1, H1, L4, L1, L3, L1, L1, H1, H4, L3, H1, L4, H4, H2, L1, L4, L1, L1, H1, H4, H3, L1, L3, L3, L2, H3, L4, L3, L2, L3, L3, L1, L2, L3, L3, H4, L3, L4, L1, L4, L3, L1, L3, L3 });
            ReelStrips_BG1[4].AddRange(new[] { H4, H2, H3, L3, H1, H1, L2, H2, H1, L3, H1, L4, H2, H3, H2, H2, L4, L4, L3, L1, L1, L3, L1, MS, MS, MS, L2, L4, H3, L2, L3, H4, L4, MS, MS, MS, L3, L4, L4, L2, L1, H3, H4, L2, H4, H4, L3, L4, H2, L3, MS, MS, MS, H3, H1, H4, H1, L1, L4, H2, L4, SC, L1, L4, L4, MS, MS, MS, L4, L2, L2, L2, H4, H2, L4, MS, MS, SC, H4, L2, H3, L4, L4, SC, H3, L4, L3, H3, H4, L3, L3, L2, L1, H4, L1, L2, H2, L4, L1, H1, H1, H1, L4, H4, L3, H3, H4, L3, L2, H4, L2, L3, L2, L1, H4, L1, L4, H2, L1, L4, L2, H4, L3, H2, L4, L1, H2, L4, L4, SC, H2, L1, H4, H3, L4, L3, L3, L2, SC, L1, L3, H3 });
            ReelStrips_BG1[5].AddRange(new[] { H3, H1, H1, L4, H2, L2, H2, L2, H3, L4, H2, L3, H1, L4, H1, L1, L4, L3, H3, H4, H2, L2, H4, MS, MS, MS, H1, L4, H2, L2, L4, H3, L3, MS, MS, MS, L2, H3, L3, L4, H4, L3, L4, H4, L4, H3, L2, L4, L4, L3, MS, MS, MS, L1, L2, L2, L2, L2, H4, L4, L4, SC, L4, L1, L3, MS, MS, MS, L4, H3, H1, H1, L1, L3, L1, MS, MS, L3, H1, L4, L4, H3, H3, L3, H2, L2, L2, L3, L3, L4, L1, H1, H4, L1, L3, L4, L1, H1, H3, H3, H2, L2, H4, H3, L1, H2, H4, H2, L2, H4, H1, H2, L3, L1, L4, SC, L2, L2, L1, H3, SC, L4, L3, L3, H4, L3, L3, L4, H4, L1, H4, H4, H2, H4, H3, SC, L2, L1, L3, L4, H4, L1 });


        }
        private void InitReelStrips_BG2()
        {
            int WILD = (int)Symbols.WD;
            int H1 = (int)Symbols.H1;
            int H2 = (int)Symbols.H2;
            int H3 = (int)Symbols.H3;
            int H4 = (int)Symbols.H4;
            int L1 = (int)Symbols.L1;
            int L2 = (int)Symbols.L2;
            int L3 = (int)Symbols.L3;
            int L4 = (int)Symbols.L4;
            int SC = (int)Symbols.SC;
            int MS = (int)Symbols.MS;

            ReelStrips_BG2[0].AddRange(new[] { L2, H3, L3, H3, L2, H2, H2, H2, H1, H1, MS, MS, MS, L1, L1, H3, L2, H4, L2, H2, H2, H2, H1, MS, MS, MS, L2, H1, SC, L2, L4, L4, L4, MS, MS, MS, L1, L2, H3, H1, L3, L1, H4, H4, H1, H1, H1, H4, L2, L3, MS, MS, MS, L4, L4, L3, L1, L1, L1, H3, H3, H3, H2, SC, L2, MS, MS, MS, L4, H4, SC, L3, L2, L2, L4, MS, MS, H4, L1, L1, L2, H3, H3, H4, L3, L1, H4, H4, SC, L3, H2, H4, L2, L3, H2, H1, L4, L4, L4, L3, L1, L1, L1, H3, H3, L1, H2, SC, H4, H4, H1, H3, H2, H4, L2, L3, H2, H1, L4, L4, L4, L3, L2, L1, L1, H3, H3, H2, L3, H4, H4, H4, L3, L3, L4, L4, L3, L3, L3, L4, L4, L4 });
            ReelStrips_BG2[1].AddRange(new[] { L4, H3, H3, H2, H1, H2, H3, L1, H3, H1, MS, MS, MS, L4, L2, L2, L2, H3, L1, H3, H3, L3, H1, MS, MS, MS, H4, H3, H4, H1, L1, L4, L3, MS, MS, MS, H3, L4, L2, L1, L4, L1, L4, L4, L3, L3, H1, H2, H2, H3, MS, MS, MS, H1, H4, L2, L4, H2, H1, H4, H2, H4, H3, H1, L4, MS, MS, MS, L1, H2, H2, L4, L2, H2, SC, MS, MS, H2, H3, H4, H3, L2, L3, H2, SC, L4, L1, L4, H2, L2, H4, H4, H3, L2, L3, L4, H3, L2, L4, L4, H4, SC, H2, L4, L4, H3, L1, H1, H2, H4, H2, H4, L4, L2, SC, H4, H1, H4, H1, H1, H2, L3, H4, H1, H2, L1, L4, H2, L3, H2, SC, H3, H4, H3, L3, H4, H1, H3, L2, L1, H4, H2 });
            ReelStrips_BG2[2].AddRange(new[] { L1, H2, H1, L4, L4, H1, H1, L1, H2, L4, MS, MS, MS, L3, SC, H3, H3, H4, H1, L1, H1, H2, MS, MS, MS, SC, H4, L3, L3, L2, H4, H1, L2, MS, MS, MS, L2, H3, L1, SC, H4, L3, L2, H2, H4, H2, L3, H4, L2, L4, MS, MS, MS, L2, H2, L2, H4, H3, L1, L4, L3, H3, L1, H2, L3, MS, MS, MS, L4, L1, H1, H4, L2, L3, L1, MS, MS, L4, L3, L4, L4, L3, L3, L4, L4, L1, L2, L4, H3, L4, L4, L2, L3, L1, L4, H4, L4, L3, H3, H2, L2, L4, H2, L4, L1, L1, H4, L2, L3, L4, L3, L3, L2, L4, H4, L2, H1, L4, L3, L4, L2, L4, H3, SC, H4, L1, H3, L3, L3, H3, L2, L2, L1, H3, SC, H4, L1, L1, L2, H4, H3, H3 });
            ReelStrips_BG2[3].AddRange(new[] { H2, L1, L4, L2, H4, L1, L1, L1, H4, L2, MS, MS, MS, L1, H3, H2, H2, H4, L4, H2, L3, H3, SC, MS, MS, MS, H2, H4, L4, L3, L4, L4, H4, MS, MS, MS, L4, L2, L1, L2, L1, H1, H1, L2, L2, H2, SC, H4, L4, L3, MS, MS, MS, L2, H4, L2, L2, L4, H3, L4, H1, SC, L2, L4, H3, MS, MS, MS, L3, L1, L4, L4, L1, L1, L2, MS, MS, H3, L4, H2, H3, L3, H4, H3, SC, L4, L4, H4, L4, H2, H3, L3, H3, L2, L4, H1, H2, L1, L1, H1, L4, L1, L3, L1, L1, H1, H4, L3, H1, L4, H4, H2, L1, L4, L1, L1, H1, H4, H3, L1, L3, L3, L2, H3, L4, L3, L2, L3, L3, L1, L2, L3, L3, H4, L3, L4, L1, L4, L3, L1, L3, L3 });
            ReelStrips_BG2[4].AddRange(new[] { H4, H2, H3, H1, H1, H1, L2, H2, H1, L3, MS, MS, MS, H3, H2, H2, L4, L4, L3, L1, L1, L3, L1, MS, MS, MS, L2, L4, H3, L2, L3, H4, L4, MS, MS, MS, L3, L4, L4, L2, L1, H3, H4, L2, H4, H4, L3, L4, H2, L3, MS, MS, MS, H3, H1, H4, H1, L1, L4, H2, L4, SC, L1, L4, L4, MS, MS, MS, L4, L2, L2, L2, H4, H2, L4, MS, MS, SC, H4, L2, H3, L4, L4, SC, H3, L4, L3, H3, H4, L3, L3, L2, L1, H4, L1, L2, H2, L4, L1, H1, H1, H1, L4, H4, L3, H3, H4, L3, L2, H4, L2, L3, L2, L1, H4, L1, L4, H2, L1, L4, L2, H4, L3, H2, L4, L1, H2, L4, L4, SC, H2, L1, H4, H3, L4, L3, L3, L2, SC, L1, L3, H3 });
            ReelStrips_BG2[5].AddRange(new[] { H3, H1, H1, L4, H2, L2, H2, L2, H3, L4, MS, MS, MS, L4, H1, L1, L4, L3, H3, H4, H2, L2, H4, MS, MS, MS, H1, L4, H2, L2, L4, H3, L3, MS, MS, MS, L2, H3, L3, L4, H4, L3, L4, H4, L4, H3, L2, L4, L4, L3, MS, MS, MS, L1, L2, L2, L2, L2, H4, L4, L4, SC, L4, L1, L3, MS, MS, MS, L4, H3, H1, H1, L1, L3, L1, MS, MS, L3, H1, L4, L4, H3, H3, L3, H2, L2, L2, L3, L3, L4, L1, H1, H4, L1, L3, L4, L1, H1, H3, H3, H2, L2, H4, H3, L1, H2, H4, H2, L2, H4, H1, H2, L3, L1, L4, SC, L2, L2, L1, H3, SC, L4, L3, L3, H4, L3, L3, L4, H4, L1, H4, H4, H2, H4, H3, SC, L2, L1, L3, L4, H4, L1 });


        }
        private void InitReelStrips_BG3()
        {
            int WILD = (int)Symbols.WD;
            int H1 = (int)Symbols.H1;
            int H2 = (int)Symbols.H2;
            int H3 = (int)Symbols.H3;
            int H4 = (int)Symbols.H4;
            int L1 = (int)Symbols.L1;
            int L2 = (int)Symbols.L2;
            int L3 = (int)Symbols.L3;
            int L4 = (int)Symbols.L4;
            int SC = (int)Symbols.SC;
            int MS = (int)Symbols.MS;

            ReelStrips_BG3[0].AddRange(new[] { L2, H3, L3, L1, L2, H2, H2, H2, H1, H1, MS, MS, MS, L1, L1, H3, L2, H4, L2, H2, H2, H2, H1, MS, MS, MS, L2, H1, SC, L2, L4, L4, L4, MS, MS, MS, L1, L2, H3, H1, L3, L1, H4, H4, H1, H1, H1, H4, L2, L3, MS, MS, MS, L4, L4, L3, L1, L1, L1, H3, H3, H3, H2, SC, L2, MS, MS, MS, L4, H4, SC, L3, L2, L2, L4, MS, MS, H4, L1, L1, L2, H3, H3, H4, L3, L1, H4, H4, SC, L3, H2, H4, L2, L3, H2, H1, L4, L4, L4, L3, L1, L1, L1, H3, H3, L1, H2, SC, H4, H4, H1, H3, H2, H4, L2, L3, H2, H1, L4, L4, L4, L3, L2, L1, L1, H3, H3, H2, L3, H4, H4, H4, L3, L3, L4, L4, L3, L3, L3, L4, L4, L4 });
            ReelStrips_BG3[1].AddRange(new[] { L4, H3, H3, H2, H2, H2, H3, L1, H3, H1, MS, MS, MS, L4, L2, L2, L2, H3, L1, H3, H3, L3, H1, MS, MS, MS, H4, H3, H4, H1, L1, L4, L3, MS, MS, MS, H3, L4, L2, L1, L4, L1, L4, L4, L3, L3, H1, H2, H2, H3, MS, MS, MS, H1, H4, L2, L4, H2, H1, H4, H2, H4, H3, H1, L4, MS, MS, MS, L1, H2, H2, L4, L2, H2, SC, MS, MS, H2, H3, H4, H3, L2, L3, H2, SC, L4, L1, L4, H2, L2, H4, H4, H3, L2, L3, L4, H3, L2, L4, L4, H4, SC, H2, L4, L4, H3, L1, H1, H2, H4, H2, H4, L4, L2, SC, H4, H1, H4, H1, H1, H2, L3, H4, H1, H2, L1, L4, H2, L3, H2, SC, H3, H4, H3, L3, H4, H1, H3, L2, L1, H4, H2 });
            ReelStrips_BG3[2].AddRange(new[] { L1, H2, H1, H3, L4, H1, H1, L1, H2, L4, MS, MS, MS, L3, SC, H3, H3, H4, H1, L1, H1, H2, MS, MS, MS, SC, H4, L3, L3, L2, H4, H1, L2, MS, MS, MS, L2, H3, L1, SC, H4, L3, L2, H2, H4, H2, L3, H4, L2, L4, MS, MS, MS, L2, H2, L2, H4, H3, L1, L4, L3, H3, L1, H2, L3, MS, MS, MS, L4, L1, H1, H4, L2, L3, L1, MS, MS, L4, L3, L4, L4, L3, L3, L4, L4, L1, L2, L4, H3, L4, L4, L2, L3, L1, L4, H4, L4, L3, H3, H2, L2, L4, H2, L4, L1, L1, H4, L2, L3, L4, L3, L3, L2, L4, H4, L2, H1, L4, L3, L4, L2, L4, H3, SC, H4, L1, H3, L3, L3, H3, L2, L2, L1, H3, SC, H4, L1, L1, L2, H4, H3, H3 });
            ReelStrips_BG3[3].AddRange(new[] { H2, L1, L4, SC, H4, L1, L1, L1, H4, L2, MS, MS, MS, L1, H3, H2, H2, H4, L4, H2, L3, H3, SC, MS, MS, MS, H2, H4, L4, L3, L4, L4, H4, MS, MS, MS, L4, L2, L1, L2, L1, H1, H1, L2, L2, H2, SC, H4, L4, L3, MS, MS, MS, L2, H4, L2, L2, L4, H3, L4, H1, SC, L2, L4, H3, MS, MS, MS, L3, L1, L4, L4, L1, L1, L2, MS, MS, H3, L4, H2, H3, L3, H4, H3, SC, L4, L4, H4, L4, H2, H3, L3, H3, L2, L4, H1, H2, L1, L1, H1, L4, L1, L3, L1, L1, H1, H4, L3, H1, L4, H4, H2, L1, L4, L1, L1, H1, H4, H3, L1, L3, L3, L2, H3, L4, L3, L2, L3, L3, L1, L2, L3, L3, H4, L3, L4, L1, L4, L3, L1, L3, L3 });
            ReelStrips_BG3[4].AddRange(new[] { H4, H2, H3, H1, H1, H1, L2, H2, H1, L3, MS, MS, MS, H3, H2, H2, L4, L4, L3, L1, L1, L3, L1, MS, MS, MS, L2, L4, H3, L2, L3, H4, L4, MS, MS, MS, L3, L4, L4, L2, L1, H3, H4, L2, H4, H4, L3, L4, H2, L3, MS, MS, MS, H3, H1, H4, H1, L1, L4, H2, L4, SC, L1, L4, L4, MS, MS, MS, L4, L2, L2, L2, H4, H2, L4, MS, MS, SC, H4, L2, H3, L4, L4, SC, H3, L4, L3, H3, H4, L3, L3, L2, L1, H4, L1, L2, H2, L4, L1, H1, H1, H1, L4, H4, L3, H3, H4, L3, L2, H4, L2, L3, L2, L1, H4, L1, L4, H2, L1, L4, L2, H4, L3, H2, L4, L1, H2, L4, L4, SC, H2, L1, H4, H3, L4, L3, L3, L2, SC, L1, L3, H3 });
            ReelStrips_BG3[5].AddRange(new[] { H3, H1, H1, L4, H2, L2, H2, L2, H3, L4, MS, MS, MS, L4, H1, L1, L4, L3, H3, H4, H2, L2, H4, MS, MS, MS, H1, L4, H2, L2, L4, H3, L3, MS, MS, MS, L2, H3, L3, L4, H4, L3, L4, H4, L4, H3, L2, L4, L4, L3, MS, MS, MS, L1, L2, L2, L2, L2, H4, L4, L4, SC, L4, L1, L3, MS, MS, MS, L4, H3, H1, H1, L1, L3, L1, MS, MS, L3, H1, L4, L4, H3, H3, L3, H2, L2, L2, L3, L3, L4, L1, H1, H4, L1, L3, L4, L1, H1, H3, H3, H2, L2, H4, H3, L1, H2, H4, H2, L2, H4, H1, H2, L3, L1, L4, SC, L2, L2, L1, H3, SC, L4, L3, L3, H4, L3, L3, L4, H4, L1, H4, H4, H2, H4, H3, SC, L2, L1, L3, L4, H4, L1 });


        }
        private void InitReelStrips_FG1()
        {
            int WILD = (int)Symbols.WD;
            int H1 = (int)Symbols.H1;
            int H2 = (int)Symbols.H2;
            int H3 = (int)Symbols.H3;
            int H4 = (int)Symbols.H4;
            int L1 = (int)Symbols.L1;
            int L2 = (int)Symbols.L2;
            int L3 = (int)Symbols.L3;
            int L4 = (int)Symbols.L4;
            int SC = (int)Symbols.SC;
            int MS = (int)Symbols.MS;

            ReelStrips_FG1[0].AddRange(new[] { L1, H3, L3, MS, MS, MS, H2, H2, L2, L1, L4, L4, L4, L2, L1, H4, L2, L3, H2, MS, MS, MS, L4, H2, H3, H4, L2, H1, SC, L2, L4, L2, L4, H1, L4, L2, L3, H2, H3, L2, H2, L1, L2, H4, H1, L1, H4, H4, L2, L3, H2, L2, H1, L3, H2, L3, L1, H4, L1, H3, H3, H1, L3, H2, L2, H4, MS, MS, H2, H4, H2, H3, H4, H1, L1, L4, MS, H1, MS, H1, L3, H2, H3, H4, L3, L1, H4, H4, H1, L3, H2, H4, L2, L3, H2, MS, L1, L1, L4, L3, L1, L1, L1, H3, H3, L1, H2, L2, H4, H4, H1, H3, H2, MS, L2, L3, H2, H3, L3, L4 });
            ReelStrips_FG1[1].AddRange(new[] { L4, H3, L4, MS, MS, MS, H3, L1, H3, H1, L4, L4, L4, H4, H2, H3, L1, H3, L1, MS, MS, MS, H1, L2, L2, L2, H4, H2, H4, H1, L1, L4, L3, L1, L4, L1, H3, L4, L2, H1, H1, L1, L4, L4, L4, L3, H1, H2, H2, H3, L2, H3, H2, L2, H4, L2, L4, L2, H1, H4, H2, H4, H3, L1, H2, L3, MS, MS, L4, H4, H2, H1, L3, H2, SC, L4, MS, H2, MS, H2, L2, H4, L3, H2, H4, L4, L1, L4, H2, L2, H4, H4, H3, L2, L3, MS, L2, L2, L4, L4, H4, H1, H2, L4, L4, H3, L1, H1, H2, H4, H2, H4, L4, MS, H1, H4, H1, H4, H1, H1 });
            ReelStrips_FG1[2].AddRange(new[] { L1, H2, H1, MS, MS, MS, L2, L1, H2, SC, L4, L4, L4, L3, L4, L3, H3, H4, H1, MS, MS, MS, H3, H1, H2, H3, H4, L3, L3, L2, H4, H1, L2, L1, H4, L3, L2, H3, L1, L1, H4, L3, L2, H2, H4, H2, L3, H4, H3, L4, L3, L3, H3, L4, L4, L2, H4, H3, L1, L4, L3, H3, L1, H2, L3, H2, MS, MS, L3, H1, H1, H4, L2, L3, L1, H2, MS, H4, MS, H3, SC, L4, L3, L4, L4, L1, L2, L4, H3, L4, L4, L2, L3, L1, L4, MS, L3, L3, H3, H2, L2, L4, H2, L4, L1, L1, H4, L2, L3, L4, L3, L3, L2, MS, L3, L2, H1, L4, L3, L4 });
            ReelStrips_FG1[3].AddRange(new[] { H2, L1, L4, MS, MS, MS, L1, L1, H4, L2, L4, L4, L4, L1, H1, H1, H1, H4, L4, MS, MS, MS, H4, L2, L1, H1, H1, H4, L4, L3, L4, L4, H4, L2, L1, H1, L4, L2, L1, L2, L1, H1, H1, L2, L2, H2, H4, H4, L4, L3, L4, L3, L4, H2, H3, L2, L2, L4, H3, L4, H1, L2, L2, H2, H2, H2, MS, MS, L2, L1, L4, L4, L1, L1, L2, H3, MS, L4, MS, L4, H2, H3, H4, H3, L3, L4, L4, H4, L4, H2, H3, L3, H3, L2, L4, MS, L4, L4, L1, H1, L4, L1, L3, L1, L1, H1, H4, L3, H1, L4, H4, H2, L1, MS, H3, L1, H1, H4, H3, L1 });
            ReelStrips_FG1[4].AddRange(new[] { H4, H2, SC, MS, MS, MS, L2, H2, H1, L3, L4, L4, L4, H3, L3, L2, L4, L4, L3, MS, MS, MS, H2, H2, L1, H3, L2, L4, H3, L2, L3, H4, L4, L4, L1, H3, L3, L4, L4, L4, L1, H3, H4, L2, H4, H4, L3, L4, H2, L3, H3, H1, H4, L3, L3, H4, H1, L1, L4, H2, L4, L3, L1, H2, L4, L3, MS, MS, L1, L2, L2, L2, H4, H2, L3, L3, MS, L3, MS, H4, L3, L3, L4, L2, H3, L4, L3, H3, H4, L3, L3, L2, L1, H4, L1, MS, L1, L1, L1, H1, H1, H1, L4, H4, L3, H3, H4, L3, L2, H4, L2, L3, L2, MS, L1, L1, L4, H2, L1, L4 });
            ReelStrips_FG1[5].AddRange(new[] { H3, H1, SC, MS, MS, MS, H2, L2, H3, H1, L4, L4, L4, H1, H1, H2, H2, H2, H3, MS, MS, MS, H4, H4, H1, H3, H1, L4, H2, L2, L4, H3, L3, L4, H4, L3, L2, H3, L3, L4, H4, L3, L4, H4, L4, H3, L2, L4, L4, L3, H4, L4, L3, L4, L1, L2, L2, L2, H4, L4, L4, L1, L4, L1, L3, H4, MS, MS, L3, H3, H1, H1, L1, L3, L1, H2, MS, L1, MS, L3, L4, L1, H3, L3, H2, L2, L2, L3, L3, L4, L1, H1, H4, L1, L3, MS, L2, L2, H3, H3, H2, L2, H4, H3, L1, H2, H4, H2, L2, H4, H1, H2, L3, MS, L1, L1, L2, L2, L1, H3 });


        }
        private void InitReelStrips_FG2()
        {
            int WILD = (int)Symbols.WD;
            int H1 = (int)Symbols.H1;
            int H2 = (int)Symbols.H2;
            int H3 = (int)Symbols.H3;
            int H4 = (int)Symbols.H4;
            int L1 = (int)Symbols.L1;
            int L2 = (int)Symbols.L2;
            int L3 = (int)Symbols.L3;
            int L4 = (int)Symbols.L4;
            int SC = (int)Symbols.SC;
            int MS = (int)Symbols.MS;

            ReelStrips_FG2[0].AddRange(new[] { L1, H3, MS, MS, MS, L3, H2, H2, L2, L1, H1, H1, H1, L2, L1, H4, L2, H4, L2, L1, H4, L2, L4, H2, H3, H4, L2, H1, SC, L2, L4, L2, L4, H1, L4, L2, L3, H2, H3, L2, H2, L1, L2, MS, MS, MS, H1, H4, L2, L3, H2, L2, H1, L3, H2, L3, L1, H4, L1, H3, H3, H1, L3, H2, L2, H4, L1, H2, H1, H4, H2, H1, H1, H1, L1, L4, L1, L2, L4, H1, L3, H2, H3, H4, L3, L1, H4, H4, H1, L3, H2, H4, L2, L3, H2, MS, MS, MS, L4, L3, L1, L1, L1, H3, H3, L1, H2, L2, H4, H4, H1, H3, H2, MS, MS, L3, H2, H3, L3, L4 });
            ReelStrips_FG2[1].AddRange(new[] { L4, H3, MS, MS, MS, H2, H3, L1, H3, H1, H4, L1, L4, H4, H1, H1, H1, H3, L1, H3, H3, L3, H1, L2, L2, L2, H4, H2, H4, H1, L1, L4, L3, L1, L4, L1, H3, L4, L2, H1, H1, L1, L4, MS, MS, MS, H1, H2, H2, H3, L2, H3, H2, L2, H4, L2, L4, L2, H1, H4, H2, H4, H3, L1, H2, L3, L2, H1, H3, H4, H2, H1, H1, H2, SC, L4, L2, L1, L3, H2, L2, H4, L3, H2, H4, L4, L1, L4, H2, L2, H4, H4, H3, L2, L3, MS, MS, MS, L4, L4, H4, H1, H2, L4, L4, H3, L1, H1, H2, H4, H2, H4, L4, MS, H1, H4, H1, H4, H1, H1 });
            ReelStrips_FG2[2].AddRange(new[] { L1, H2, MS, MS, MS, H1, L2, L1, H2, SC, H2, H3, H2, L3, L4, L3, H3, H4, H1, L1, H1, H2, H3, H1, H2, H3, H4, L3, L3, L2, H4, H1, L2, L1, H4, L3, L2, H3, L1, L1, H4, L3, L2, MS, MS, MS, L3, H4, H3, L4, L3, L3, H3, L4, L4, L2, H4, H3, L1, L4, L3, H3, L1, H2, L3, H2, L3, L4, L1, H1, H1, H4, L2, L3, L1, H2, L3, H1, L2, H3, L4, L4, L3, L4, L4, L1, L2, L4, H3, L4, L4, L2, L3, L1, L4, MS, MS, MS, H3, H2, L2, L4, H2, L4, L1, L1, H4, L2, L3, L4, L3, L3, L2, MS, L3, L2, H1, L4, L3, L4 });
            ReelStrips_FG2[3].AddRange(new[] { H2, L1, MS, MS, MS, L1, L1, L1, H4, L2, L2, L1, L1, L1, H1, H1, H1, H4, L4, H2, L3, H3, H4, L2, L1, H1, H1, H4, L4, L3, L4, L4, H4, L2, L1, H1, L4, L2, L1, L2, L1, H1, H1, MS, MS, MS, H4, H4, L4, L3, L4, L3, L4, H2, H3, L2, L2, L4, H3, L4, H1, L2, L2, H2, H2, H2, L4, L3, L2, L1, L4, L4, L1, L1, L2, H3, L4, H2, L1, L4, H2, H3, H4, H3, L4, L4, L4, H4, L4, H2, H3, L3, H3, L2, L4, MS, MS, MS, L1, H1, L4, L1, L3, L1, L1, H1, H4, L3, H1, L4, H4, H2, L1, MS, H3, L1, H1, H4, H3, L1 });
            ReelStrips_FG2[4].AddRange(new[] { H4, H2, MS, MS, MS, H3, L2, H2, H1, L3, H4, L1, L2, H3, L3, L2, L4, L4, L3, L1, L1, H2, H2, H2, SC, H3, L2, L4, H3, L2, L3, H4, L4, L4, L1, H3, L3, L4, L4, L4, L1, H3, H4, MS, MS, MS, L3, L4, H2, L3, H3, H1, H4, L3, L3, H4, H1, L1, L4, H2, L4, L3, L1, H2, L4, L3, L1, L2, L3, L2, L2, L2, H4, H2, L3, L3, H2, H3, H1, H4, L3, L3, L4, L2, H3, L4, L3, H3, H4, L3, L3, L2, L1, H4, L1, MS, MS, MS, L1, H1, H1, H1, L4, H4, L3, H3, H4, L3, L2, H4, L2, L3, L2, MS, L1, L1, L4, H2, L1, L4 });
            ReelStrips_FG2[5].AddRange(new[] { H3, H1, MS, MS, MS, L2, H2, L2, H3, SC, H4, H1, L4, L4, H1, H2, H2, H2, H3, H4, H2, L2, H4, H4, H1, H3, H1, L4, H2, L2, L4, H3, L3, L4, H4, L3, L2, H3, L3, L4, H4, L3, L4, MS, MS, MS, L2, L4, L4, L3, H4, L4, L3, L4, L1, L2, L2, L2, H4, L4, L4, L1, L4, L1, L3, H4, L2, L1, L4, H3, H1, H1, L1, L3, L1, H2, H3, H4, H2, L3, L4, L1, H3, L3, H2, L2, L2, L3, L3, L4, L1, H1, H4, L1, L3, MS, MS, MS, H3, H3, H2, L2, H4, H3, L1, H2, H4, H2, L2, H4, H1, H2, L3, MS, L1, L1, L2, L2, L1, H3 });


        }
        private void InitReelStrips_FG3()
        {
            int WILD = (int)Symbols.WD;
            int H1 = (int)Symbols.H1;
            int H2 = (int)Symbols.H2;
            int H3 = (int)Symbols.H3;
            int H4 = (int)Symbols.H4;
            int L1 = (int)Symbols.L1;
            int L2 = (int)Symbols.L2;
            int L3 = (int)Symbols.L3;
            int L4 = (int)Symbols.L4;
            int SC = (int)Symbols.SC;
            int MS = (int)Symbols.MS;

            ReelStrips_FG3[0].AddRange(new[] { L2, H3, L3, H1, L2, MS, MS, MS, H1, H1, L1, MS, MS, H1, L1, H3, L2, H4, L2, H2, H2, H2, H1, MS, MS, MS, L2, H1, H1, L2, L4, L4, L4, MS, MS, MS, L1, L2, H3, H1, L3, L1, H4, H4, H1, H1, H1, H4, L2, L3, MS, MS, MS, L4, L4, L3, L1, L1, L1, H3, H3, H3, H2, SC, L2, MS, MS, MS, L4, H4, SC, L3, L2, L2, L4, MS, MS, H4, L1, L1, L2, H3, H3, H4, L3, L1, H4, H4, H4, L3, H2, H4, L2, L3, MS, MS, MS, L4, L4, L3, L1, L1, L1, H3, H3, L1, H2, H3, H4, H4, H1, H3, H2, H4, L2, L3, H2, H1, L4, L4, L4, L3, L2, L1, L1, H3, H3, H2, L3, H4, H4, H4, L3, L3, L4, L4, L3, L3, L3, L4, L4, L4 });
            ReelStrips_FG3[1].AddRange(new[] { L4, H3, H3, H2, H2, MS, MS, MS, H3, H1, L2, MS, MS, L4, L2, L2, L2, H3, L1, H3, H3, L3, H1, MS, MS, MS, H4, H3, H4, H1, L1, L4, L3, MS, MS, MS, H3, L4, L2, L1, L4, L1, L4, L4, L3, L3, H1, H2, H2, H3, MS, MS, MS, H1, H4, L2, L4, H2, H1, H4, H2, H4, H3, H1, L4, MS, MS, MS, L1, H2, H2, L4, L2, H2, L3, MS, MS, H2, H3, H4, H3, L2, L3, H2, L4, L4, L1, L4, H2, L2, H4, H4, H3, L2, MS, MS, MS, L2, L4, L4, H4, H1, H2, L4, L4, H3, L1, H1, H2, H4, H2, H4, L4, L2, L1, H4, H1, H4, H1, H1, H2, L3, H4, H1, H2, L1, L4, H2, L3, H2, H1, H3, H4, H3, L3, H4, H1, H3, L2, L1, H4, H2 });
            ReelStrips_FG3[2].AddRange(new[] { L1, H2, H1, H1, L4, MS, MS, MS, H2, L4, L3, MS, MS, L3, H3, H3, H3, H4, H1, L1, H1, H2, MS, MS, MS, L3, H4, L3, L3, L2, H4, H1, L2, MS, MS, MS, L2, H3, L1, H1, H4, L3, L2, H2, H4, H2, H2, H4, L2, L4, MS, MS, MS, L2, H2, L2, H4, H3, L1, L4, L3, H3, L1, H2, L3, MS, MS, MS, L4, L1, H1, H4, L2, L3, L1, MS, MS, L4, L3, L4, L4, L3, L3, L4, L4, L1, L2, L4, H3, L4, L4, L2, L3, L1, MS, MS, MS, L3, H3, H2, L2, L4, H2, L4, L1, L1, H4, L2, L3, L4, L3, L3, L2, L4, H4, L2, H1, L4, L3, L4, L2, L4, H3, H4, H4, L1, H3, L3, L3, H3, L2, L2, L1, H3, SC, H4, L1, L1, L2, H4, H3, H3 });
            ReelStrips_FG3[3].AddRange(new[] { H2, L1, L4, H1, H4, MS, MS, MS, H4, L2, L4, MS, MS, L1, H3, H2, H2, H4, L4, H2, L3, H3, L2, MS, MS, MS, H2, H4, L4, L3, L4, L4, H4, MS, MS, MS, L4, L2, L1, L2, L1, H1, H1, L2, L2, H2, H3, H4, L4, L3, MS, MS, MS, L2, H4, L2, L2, L4, H3, L4, H1, H1, L2, L4, H3, MS, MS, MS, L3, L1, L4, L4, L1, L1, L2, MS, MS, H3, L4, H2, H3, L3, H4, H3, L4, L4, L4, H4, L4, H2, H3, L3, H3, L2, MS, MS, MS, L1, L1, H1, L4, L1, L3, L1, L1, H1, H4, L3, H1, L4, H4, H2, L1, L4, L1, L1, H1, H4, H3, L1, L3, L3, L2, H3, L4, L3, L2, L3, L3, L1, L2, L3, L3, H4, L3, L4, L1, L4, L3, L1, L3, L3 });
            ReelStrips_FG3[4].AddRange(new[] { H4, H2, H3, H1, H1, MS, MS, MS, H1, L3, H1, MS, MS, H3, H2, H2, L4, L4, L3, L1, L1, L3, L1, MS, MS, MS, L2, L4, H3, L2, L3, H4, L4, MS, MS, MS, L3, L4, L4, L2, L1, H3, H4, L2, H4, H4, L3, L4, H2, L3, MS, MS, MS, H3, H1, H4, H1, L1, L4, H2, L4, H2, L1, L4, L4, MS, MS, MS, L4, L2, L2, L2, H4, H2, L4, MS, MS, L2, H4, L2, H3, L4, L4, L1, H3, L4, L3, H3, H4, L3, L3, L2, L1, H4, MS, MS, MS, L4, L1, H1, H1, H1, L4, H4, L3, H3, H4, L3, L2, H4, L2, L3, L2, L1, H4, L1, L4, H2, L1, L4, L2, H4, L3, H2, L4, L1, H2, L4, L4, H3, H2, L1, H4, H3, L4, L3, L3, L2, SC, L1, L3, H3 });
            ReelStrips_FG3[5].AddRange(new[] { H3, H1, H1, H1, H2, MS, MS, MS, H3, L4, H2, MS, MS, L4, H1, L1, L4, L3, H3, H4, H2, L2, H4, MS, MS, MS, H1, L4, H2, L2, L4, H3, L3, MS, MS, MS, L2, H3, L3, L4, H4, L3, L4, H4, L4, H3, L2, L4, L4, L3, MS, MS, MS, L1, L2, L2, L2, L2, H4, L4, L4, H3, L4, L1, L3, MS, MS, MS, L4, H3, H1, H1, L1, L3, L1, MS, MS, L3, H1, L4, L4, H3, H3, L3, H2, L2, L2, L3, L3, L4, L1, H1, H4, L1, MS, MS, MS, H1, H3, H3, H2, L2, H4, H3, L1, H2, H4, H2, L2, H4, H1, H2, L3, L1, L4, L3, L2, L2, L1, H3, H2, L4, L3, L3, H4, L3, L3, L4, H4, L1, H4, H4, H2, H4, H3, SC, L2, L1, L3, L4, H4, L1 });


        }
    }
}
