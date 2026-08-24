using AmazonianTrail.ConfigHandler;
using System;
using System.Collections.Generic;
using System.Text;
using static AmazonianTrail.ConfigHandler.GameConfig;

namespace AmazonianTrail.ProfileHandler
{
    public class BaseBetProfiles : IGameProfile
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
        public int[] BG_Profile_Weights { get; } = { 80, 68,  5};
        public int[] FG_ReelSet_Weights_Normal { get; } = { 1, 0, 9 };
        public int[] FG_ReelSet_Weights_Low_Wins { get; } = { 0, 0, 1 };
        public int[] FG_ReelSet_Weights_High_Wins { get; } = { 0, 1, 0 };
        public List<int> HorizontalReelBG { get; }
        public List<int> HorizontalReelFG { get; }

        public BaseBetProfiles()
        {
            ReelStrips_BG1 = new List<int>[config.NumReels];
            MysteryWeights_BG1 = new int[] { 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1 };
            ReelStrips_BG2 = new List<int>[config.NumReels];
            MysteryWeights_BG2 = new int[] { 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1 };
            ReelStrips_BG3 = new List<int>[config.NumReels];
            MysteryWeights_BG3 = new int[] { 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1 };
            ReelStrips_FG1 = new List<int>[config.NumReels];
            MysteryWeights_FG1 = new int[] { 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1 };
            ReelStrips_FG2 = new List<int>[config.NumReels];
            MysteryWeights_FG2 = new int[] { 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1 };
            ReelStrips_FG3 = new List<int>[config.NumReels];
            MysteryWeights_FG3 = new int[] { 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1 };
            HorizontalReelBG = new List<int> ();
            HorizontalReelFG = new List<int> ();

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
            InitHorizontalReelBG();
            InitHorizontalReelFG();
        }
        private void InitReelStrips_BG1()
        {
            int WILD = (int)Symbols.WD;
            int H1 = (int)Symbols.H1;
            int H2 = (int)Symbols.H2;
            int H3 = (int)Symbols.H3;
            int H4 = (int)Symbols.H4;
            int H5 = (int)Symbols.H5;
            int L1 = (int)Symbols.L1;
            int L2 = (int)Symbols.L2;
            int L3 = (int)Symbols.L3;
            int L4 = (int)Symbols.L4;
            int L5 = (int)Symbols.L5;
            int L6 = (int)Symbols.L6;
            int SC = (int)Symbols.SC;

            ReelStrips_BG1[0].AddRange(new[] { H1, H4, H3, L5, L2, L3, H5, H2, H1, H3, H5, H2, L4, L5, L2, L6, H3, L4, L4, H3, H5, L2, L4, H3, H5, L2, H1, L4, L5, L6, H3, L4, H5, H3, H5, L2, L4, H3, H5, L2, H1, L4, L2, H3, H5, L2, L3, L4, H5, L6, H3, L4, H2, H3, H5, L2, L4, H3, H5, L2, H3, H5, L2, L4, H3, H5, L2, H1, L4, L6, L6, H3, L4, L2, H3, H5, L2, L4, H3, H5, L2, H1, L4, SC, H3, L4, H3, H5, L2, H3, H5, H3, L4, H3, H5, L2, H1, L4, H2, L6, H3, L4, L3, H3, H5, L2, L4, H3, H5, L2, H3, H5, L2, L4, H3, H5, L2, H3, H5, SC, L4, H3, H5, L2, H1, L4, L5, L6, H3, L4, H1, H3, H5, L2, L4, H3, H5, SC, H1, H3, H5, L2 });
            ReelStrips_BG1[1].AddRange(new[] { H1, L3, L3, L4, SC, L2, L1, H2, H1, H4, L1, H4, L2, WILD, L3, L6, H4, L5, SC, H4, L1, L3, L5, H4, L1, L3, H2, L5, WILD, L6, H4, L5, WILD, H4, L1, SC, L5, H4, H1, L3, H2, L5, L3, H4, L1, L3, WILD, L5, L1, L6, H4, L5, H2, H4, L1, L3, L5, WILD, L1, L3, H4, L1, L3, L5, H1, L1, L3, H2, L5, H2, L6, H3, L5, H2, H4, L1, L3, WILD, H4, L1, L3, H2, L5, SC, H4, L5, H4, L1, L3, H4, SC, L3, L5, H4, L1, L3, H2, L5, SC, L6, H4, L5, H2, H4, L1, WILD, L5, H4, L1, L3, H4, L1, L3, L5, H4, L1, L3, H4, L1, SC, L5, H4, L1, L3, H2, L5, SC, L6, H4, L5, H2, H4, L1, L3, L5, H4, L1, L5, H2, H4, L1, L3 });
            ReelStrips_BG1[2].AddRange(new[] { H1, L3, L3, L1, SC, L5, L6, L6, H1, L5, SC, L6, L1, WILD, L6, H3, H1, L1, WILD, H2, L5, H2, L5, L2, L2, L5, L2, WILD, L3, L2, L4, L5, WILD, L3, L4, SC, L1, L2, H1, L3, L3, L1, L3, L5, L6, H5, WILD, L2, L4, L3, H5, L6, L5, L4, L4, L3, L1, WILD, L3, H3, L3, L4, L5, SC, H1, L1, L2, L3, L4, L3, L4, H4, L2, L2, L4, L5, H5, WILD, L1, L1, L2, H5, L5, H4, L3, L1, H4, H5, SC, L3, L6, H4, L2, L3, H2, L5, L6, H5, L4, L3, L1, L2, L3, H3, H3, WILD, L6, SC, H4, H2, H5, L5, H5, H4, L2, L3, H2, H5, L5, SC, L4, L3, L2, L1, L5, L6, L5, H2, L3, H5, H4, L6, L3, L3, L4, L4, L3, SC, L3, L4, L4, L4 });
            ReelStrips_BG1[3].AddRange(new[] { H1, L2, L3, L2, SC, L5, L6, L6, H1, L5, L5, L6, L1, WILD, L6, H3, L2, L1, WILD, H2, L5, H2, L5, L2, L2, L5, L2, H1, WILD, L2, L4, L5, L6, WILD, L4, L5, L1, L2, H1, L4, L3, L1, L2, L5, L6, H5, WILD, L2, L4, L3, H5, L6, L5, L4, L4, L3, L1, WILD, L3, H3, L3, L4, L5, SC, H1, L1, L2, L3, L4, L3, L3, WILD, L2, L2, L4, L5, H5, WILD, L1, L1, L2, H5, L5, H4, L3, L1, H4, L5, SC, L3, L6, H4, L2, L3, H2, L5, L6, H5, L4, L3, L1, L2, L3, H3, H3, WILD, L6, SC, H4, H3, H5, L5, H5, H4, L2, L3, H2, H5, L5, SC, L4, L3, L2, L1, L5, L6, L5, H2, L3, H5, H4, L6, L3, L3, SC, L4, L3, L3, L3, L4, L4, L4 });
            ReelStrips_BG1[4].AddRange(new[] { H1, L5, L3, L3, SC, L5, L6, L6, SC, H1, L5, L6, L1, WILD, H3, H3, L2, L3, WILD, H2, L5, H2, L5, L2, L2, L5, L2, L2, WILD, L2, L2, L5, L6, L3, WILD, L5, L1, L2, H1, L5, L3, L1, L3, L5, L6, H5, WILD, L2, L4, L3, H5, L6, L5, L4, L4, L3, L1, WILD, L3, H3, L3, L4, L5, SC, H1, L1, L2, L3, L4, L3, SC, WILD, L2, L2, L4, L5, H5, WILD, L1, L1, L2, H5, L5, H4, L3, L1, H4, L6, SC, L3, L6, H4, L2, L3, H2, L5, L6, H5, L4, L3, L1, L2, L3, H3, H3, WILD, L6, SC, H4, H4, H5, L5, H5, H4, L2, L3, H2, H5, L5, SC, L4, L3, L2, L1, L5, L6, L5, H2, L3, H5, H4, SC, L3, L3, L4, L4, L3, SC, L3, L4, L4, L4 });
            ReelStrips_BG1[5].AddRange(new[] { H1, H3, L3, L4, L2, L5, L6, L6, H1, L5, L5, L6, L1, L2, L6, H3, L2, L1, L2, H2, L5, H2, L5, L1, L2, L5, L2, L3, H1, L2, L4, L5, L6, L3, L4, L5, L1, L2, H3, L6, L3, H1, H3, L5, L6, H5, L5, L2, L4, L3, H5, L6, L5, L4, L4, L3, L1, L2, L3, H3, L3, L4, L5, SC, L2, L1, L2, H1, L4, L3, L2, L3, L2, L2, L4, L5, H5, H4, L1, L1, L2, H5, L5, H4, L3, L1, H4, H4, SC, L3, L6, H4, L2, L3, H2, L5, L6, H5, L4, L3, L1, L2, L3, H3, H3, L1, L6, SC, H4, H1, H5, L5, H5, H4, L2, L3, H2, H5, L5, L3, L4, L3, L2, L1, L5, L1, L5, H2, L3, H5, H4, L6, L3, L3, L4, L4, L3, L3, L3, L4, L4, L4 });

        }
        private void InitReelStrips_BG2()
        {
            int WILD = (int)Symbols.WD;
            int H1 = (int)Symbols.H1;
            int H2 = (int)Symbols.H2;
            int H3 = (int)Symbols.H3;
            int H4 = (int)Symbols.H4;
            int H5 = (int)Symbols.H5;
            int L1 = (int)Symbols.L1;
            int L2 = (int)Symbols.L2;
            int L3 = (int)Symbols.L3;
            int L4 = (int)Symbols.L4;
            int L5 = (int)Symbols.L5;
            int L6 = (int)Symbols.L6;
            int SC = (int)Symbols.SC;

            ReelStrips_BG2[0].AddRange(new[] { H2, H2, L3, L1, L3, L2, L1, H2, H3, H4, L1, H4, H1, H5, H1, L6, H4, L5, H2, H4, L1, L2, L5, H4, L1, L3, H2, L5, L3, L6, H4, L5, H2, H4, L1, L3, L5, H4, L1, L3, H2, L5, H2, H4, L1, L3, H2, L5, L3, L6, H4, L5, H2, H4, L1, L3, L5, H4, L1, L3, H4, L1, L3, L5, H4, L1, L3, H2, L5, SC, L6, H4, L5, H2, H4, L2, L3, L5, H4, L1, L3, H2, L5, L4, H4, L5, H4, L1, L3, H4, L1, L3, L5, H4, L1, L3, H2, L5, SC, L6, H4, L5, H2, H4, L1, L3, L5, H4, L1, L3, H4, L1, L3, L5, H4, L1, L6, H4, L1, L3, L5, H4, L1, L3, H2, L5, SC, L6, H4, L5, H2, H4, L1, L3, L5, H4, L1, L5, H2, H4, L1, L3 });
            ReelStrips_BG2[1].AddRange(new[] { H3, L2, L2, L5, WILD, L3, H5, H5, SC, H3, H5, H3, H1, WILD, L2, L6, H3, L4, H1, H3, L2, SC, L4, H3, H5, L2, H1, L4, SC, L6, H3, L4, H4, H3, H5, H2, L4, H3, H5, WILD, H1, L4, H3, H3, H5, L2, H1, L4, H2, L6, H3, L4, H1, H3, H5, L2, L2, H3, H5, L2, WILD, WILD, L2, L4, H3, H5, L2, H1, L4, SC, L6, H3, L4, H1, H3, SC, L2, L4, H3, H5, L2, WILD, L4, SC, H3, L4, H3, H5, L2, H3, H5, L2, L4, H3, H4, L2, H1, L4, SC, L6, H3, L4, H1, H3, H5, L2, L4, H3, H5, L2, H3, H5, L2, L4, H3, SC, L2, H3, H5, L2, L4, H3, H5, L2, H1, L4, SC, L6, H3, L4, H1, H3, H5, L2, L4, H3, SC, L4, H1, H3, H5, L2 });
            ReelStrips_BG2[2].AddRange(new[] { H4, H3, L3, H3, WILD, H3, L6, L6, H1, L5, L5, L6, H1, WILD, L6, H3, L2, L1, L2, H2, L5, SC, L4, L1, L2, L5, L2, L3, SC, L2, L4, L5, L6, L3, L4, L5, L1, L2, WILD, H1, L3, L1, L3, L5, L6, H5, L5, H3, L4, L3, H5, L6, L5, L4, L4, L3, L3, L2, L3, H3, WILD, WILD, L5, SC, L2, L1, L2, L3, L4, L3, SC, L3, L2, L2, L4, L5, H5, H4, L1, L1, L2, WILD, L5, H4, L3, L1, H4, H4, SC, L3, L6, H4, L2, L3, L2, L5, L6, H5, L4, L3, L1, L2, L3, H3, H3, L1, L6, SC, H4, H4, H5, L5, H5, H4, L2, L3, SC, H5, L5, L6, L4, L3, L2, L1, L5, L6, L5, H2, L3, H5, H4, L6, L3, L3, L4, L4, L3, L1, L3, L4, L5, L6 });
            ReelStrips_BG2[3].AddRange(new[] { H5, H3, L3, L1, WILD, L5, L6, L6, H5, L5, L5, L6, H1, WILD, L6, H3, L2, L1, L2, H2, L3, SC, L5, L1, L2, L5, L2, H1, SC, L2, L3, L5, L6, L3, L4, L5, L1, L2, WILD, H2, L3, L1, L3, L5, L6, H5, H5, L2, L4, L3, H5, L6, L5, L4, L4, L3, L4, L2, L3, H3, WILD, WILD, L5, SC, L2, L1, L2, L3, L4, L3, SC, L3, L2, L2, L4, L5, H5, H4, L1, L1, L2, WILD, L5, H4, L3, L1, H4, H4, SC, L3, L6, H4, L2, L3, L5, L5, L6, H5, L4, L3, L1, L2, L3, H3, H3, L1, L6, SC, H4, H4, H5, L5, H5, H4, L2, L3, SC, H5, L5, L6, L4, L3, L2, L1, L5, L6, L5, H2, L3, H5, H4, L6, L3, L3, L4, L4, SC, L2, L3, L4, L5, L6 });
            ReelStrips_BG2[4].AddRange(new[] { H2, H3, L3, H3, WILD, L5, H2, L6, H5, L5, L5, L6, H1, L1, WILD, H3, L2, L3, L2, H2, L5, SC, L5, L1, SC, L5, L2, L2, SC, L2, L4, L5, L6, L3, L4, L5, L1, L2, WILD, H3, L3, L1, L3, L5, L6, H5, H1, L2, L4, L3, H5, L6, L5, L4, L4, L3, L2, L2, L3, H3, WILD, WILD, L5, SC, L2, L1, L2, L3, L4, L3, SC, L3, L2, L2, L4, L5, H5, H4, L1, L1, L2, WILD, L5, H4, L3, L1, H4, H4, SC, L3, L6, H4, L2, L3, L4, L5, L6, H5, L4, L3, L1, L2, L3, H3, H3, L1, L6, SC, H4, H4, H5, L5, H5, H4, L2, L3, SC, H5, L5, L6, L4, L3, L2, L1, L5, L6, L5, H2, L3, H5, H4, L6, L3, L3, L4, L4, L3, L2, L4, L4, L5, L6 });
            ReelStrips_BG2[5].AddRange(new[] { H4, H3, L3, H1, L2, L5, H3, L6, H5, L5, L5, L6, H1, L1, L6, H3, L2, L1, L2, H2, L5, H2, L5, L1, L2, SC, L2, L3, L4, L2, L4, L5, L6, L3, L4, L5, L1, L2, H3, H1, L3, L1, L3, L5, L6, H5, L5, L2, L4, L3, H5, L6, L5, L4, L4, L3, L1, L2, L3, H3, L3, L4, L5, SC, L2, L1, L2, L3, L4, L3, H4, L3, L2, L2, L4, L5, H5, H4, L1, L1, L2, H5, L5, H4, L3, L1, H4, H4, H2, L3, L6, H4, L2, L3, H2, L5, L6, H5, L4, L3, L1, L2, L3, H3, H3, L1, L6, SC, H4, H4, H5, L5, H5, H4, L2, L3, L1, H5, L5, L6, L4, L3, L2, L1, L5, L6, L5, H2, L3, H5, H4, L6, L3, L3, L4, L4, L2, L1, L2, L4, L5, L6 });

        }
        private void InitReelStrips_BG3()
        {
            int WILD = (int)Symbols.WD;
            int H1 = (int)Symbols.H1;
            int H2 = (int)Symbols.H2;
            int H3 = (int)Symbols.H3;
            int H4 = (int)Symbols.H4;
            int H5 = (int)Symbols.H5;
            int L1 = (int)Symbols.L1;
            int L2 = (int)Symbols.L2;
            int L3 = (int)Symbols.L3;
            int L4 = (int)Symbols.L4;
            int L5 = (int)Symbols.L5;
            int L6 = (int)Symbols.L6;
            int SC = (int)Symbols.SC;


            ReelStrips_BG3[0].AddRange(new[] { H1, H4, H5, L5, L2, L3, SC, H2, H4, H3, H5, SC, L4, H1, H1, H1, H3, L4, L4, H3, SC, L2, L4, H3, H5, SC, H1, L4, SC, L6, H3, L4, H5, H3, H5, SC, L4, H3, H1, L2, H5, L4, SC, H3, H5, L2, H1, SC, H5, L6, H3, SC, H2, H3, H5, L2, SC, H3, H5, L2, H3, H5, SC, L4, H3, H5, L2, SC, L4, L6, L6, H3, L4, H1, SC, H5, L2, L4, H3, H5, L2, H1, L4, SC, H3, L4, H3, H5, L2, SC, H5, H3, L4, H3, H5, SC, H1, L4, H2, L6, H3, L4, SC, H3, H5, L2, L4, H3, H5, L2, H3, SC, L2, L4, H3, H5, L2, H3, H5, SC, L4, H3, H5, L2, H1, L4, SC, L6, H3, L4, H1, H3, SC, L2, L4, H3, H5, SC, H1, H3, H5, L2 });
            ReelStrips_BG3[1].AddRange(new[] { H1, H1, H2, L4, L3, SC, L1, H2, H4, H4, SC, H4, SC, H1, H1, H1, H4, L5, H2, H4, L1, L3, L5, H4, L1, SC, H1, L5, SC, L6, H4, L5, SC, H4, L1, SC, L5, H4, H1, L3, H2, L5, SC, H4, L1, L3, H2, L5, SC, L6, H4, L5, H2, H4, L1, L3, L5, SC, L1, L3, H4, L1, L3, L5, H4, L1, L3, H2, L5, SC, L6, H4, L5, H1, H4, L1, L3, L5, H4, L1, L3, H2, L5, SC, H4, L5, H4, L1, L3, H4, SC, L3, L5, H4, L1, L3, H2, L5, SC, L6, H4, L5, H2, H4, L1, L3, L5, H4, L1, L3, H4, L1, L3, L5, H4, L1, L3, H4, L1, SC, L5, H4, L1, L3, H2, L5, SC, L6, H4, L5, H2, H4, L1, L3, L5, H4, L1, L5, H2, H4, L1, L3 });
            ReelStrips_BG3[2].AddRange(new[] { H1, H2, L2, L1, L2, SC, L6, L6, L1, L5, SC, L6, L1, H1, H1, H1, SC, L1, L2, H2, L5, H2, L5, SC, L2, L5, H1, SC, SC, L2, L4, SC, L6, L3, L4, SC, L1, L2, H1, H1, L3, L1, L3, L5, L6, H5, L5, SC, L4, L3, H5, L6, L5, L4, L4, L3, L1, SC, L3, H3, L3, L4, L5, SC, L2, L1, L2, L3, L4, L3, SC, L3, L2, H1, L4, L5, H5, H4, L1, L1, L2, H5, L5, H4, L3, L1, H4, H5, SC, L3, L6, H4, L2, L3, H2, L5, L6, H5, L4, L3, L1, L2, L3, H3, H3, L1, L6, SC, H4, H2, H5, L5, H5, H4, L2, L3, H2, H5, L5, SC, L4, L3, L2, L1, L5, L6, L5, H2, L3, H5, H4, L6, L3, L3, L4, L4, L3, SC, L3, L4, L4, L4 });
            ReelStrips_BG3[3].AddRange(new[] { H1, H3, L6, L2, L2, SC, L6, L6, L2, L5, SC, L6, L1, H1, H1, H1, L2, L1, L2, H2, L5, H2, L5, SC, L2, L5, H1, H1, SC, L2, L4, SC, L6, L3, L4, L5, L1, L2, H1, H1, L3, L1, SC, L5, L6, H5, L5, SC, L4, L3, H5, L6, L5, L4, L4, L3, L1, SC, L3, H3, L3, L4, L5, SC, L2, L1, L2, L3, L4, L3, SC, L3, L2, H1, L4, L5, H5, H4, L1, L1, L2, H5, L5, H4, L3, L1, H4, L5, SC, L3, L6, H4, L2, L3, H2, L5, L6, H5, L4, L3, L1, L2, L3, H3, H3, L1, L6, SC, H4, H3, H5, L5, H5, H4, L2, L3, H2, H5, L5, SC, L4, L3, L2, L1, L5, L6, L5, H2, L3, H5, H4, L6, L3, L3, SC, L4, L3, L3, L3, L4, L4, L4 });
            ReelStrips_BG3[4].AddRange(new[] { H1, H4, L3, L3, L2, SC, L6, L6, SC, L5, L5, L6, L1, H1, H1, H1, L2, L3, L2, H2, L5, H2, L5, SC, L2, L5, H1, L2, SC, L2, L2, SC, L6, L3, L4, L5, L1, L2, H1, H1, L3, L1, SC, L5, L6, H5, L5, SC, L4, L3, H5, L6, L5, L4, L4, L3, L1, SC, L3, H3, L3, L4, L5, SC, L2, L1, L2, L3, L4, L3, SC, L3, L2, H1, L4, L5, H5, H4, L1, L1, L2, H5, L5, H4, L3, L1, H4, L6, SC, L3, L6, H4, L2, L3, H2, L5, L6, H5, L4, L3, L1, L2, L3, H3, H3, L1, L6, SC, H4, H4, H5, L5, H5, H4, L2, L3, H2, H5, L5, SC, L4, L3, L2, L1, L5, L6, L5, H2, L3, H5, H4, SC, L3, L3, L4, L4, L3, SC, L3, L4, L4, L4 });
            ReelStrips_BG3[5].AddRange(new[] { H1, H3, SC, L4, L2, L5, L6, L6, SC, L5, L5, L6, SC, H1, H1, H1, L2, L1, L2, SC, L5, H2, L5, L1, L2, L5, H1, L3, SC, L2, L4, L5, L6, L3, SC, L5, L1, L2, H1, SC, L3, L1, SC, L5, L6, H5, L5, L2, L4, SC, H5, L6, L5, L4, L4, SC, L1, L2, L3, H3, L3, L4, L5, SC, L2, L1, L2, L3, L4, SC, L2, L3, L2, H1, L4, L5, H5, SC, L1, L1, L2, H5, SC, H4, L3, L1, H4, H4, SC, L3, L6, H4, L2, L3, H2, SC, L6, H5, L4, L3, L1, L2, SC, H3, H3, L1, L6, SC, H4, H1, H5, L5, H5, H4, L2, L3, H2, H5, L5, L3, L4, L3, L2, L1, L5, L1, L5, H2, L3, H5, H4, L6, L3, L3, L4, L4, L3, L3, L3, L4, L4, L4 });
        }
        private void InitReelStrips_FG1()
        {
            int WILD = (int)Symbols.WD;
            int H1 = (int)Symbols.H1;
            int H2 = (int)Symbols.H2;
            int H3 = (int)Symbols.H3;
            int H4 = (int)Symbols.H4;
            int H5 = (int)Symbols.H5;
            int L1 = (int)Symbols.L1;
            int L2 = (int)Symbols.L2;
            int L3 = (int)Symbols.L3;
            int L4 = (int)Symbols.L4;
            int L5 = (int)Symbols.L5;
            int L6 = (int)Symbols.L6;
            int SC = (int)Symbols.SC;

            ReelStrips_FG1[0].AddRange(new[] { H2, H3, L2, L5, L2, L3, H3, H2, H4, H3, H5, H3, L4, L1, SC, L6, H3, L4, H2, H3, H5, L2, L4, H3, H5, L2, H2, L4, SC, L6, H3, L4, H2, H3, H5, L2, L4, H3, H5, L2, H2, H4, SC, H3, H5, L2, H2, L4, SC, L6, H3, L4, H2, H3, H5, L2, L4, H3, H5, L2, H3, H5, L2, L4, H3, H5, L2, H2, L4, SC, L6, H3, L4, H2, H3, H5, L2, L4, H3, H1, L2, H2, L4, SC, H3, L4, H2, H5, L2, H3, H5, L2, L4, H3, H1, L2, H2, L4, SC, L6, H3, L4, H2, H3, H5, L2, H1, H3, H5, L2, H3, H5, L2, L4, H1, H5, L2, H3, H5, L2, L4, H3, H5, L2, H2, L4, SC, L6, H3, L4, H2, H3, H5, L2, L4, H3, H5, L4, H2, H3, H5, L2 });
            ReelStrips_FG1[1].AddRange(new[] { L4, H2, L3, L4, L3, L2, L1, H2, WILD, H4, L1, H4, L5, H5, SC, L6, H4, L5, H2, H4, L1, L3, L5, H4, L1, L3, H2, L5, H1, H2, H4, L5, H2, H4, L1, L3, L5, H4, L1, L3, H2, L5, SC, H4, L1, L2, H2, L5, SC, L6, H4, L5, H2, H4, L1, L3, L5, H4, L1, L3, H4, L1, L3, L5, H2, L1, L3, H2, L5, SC, L6, H4, L5, H2, H4, L1, L3, L5, H4, L1, L3, H2, L5, SC, H2, L5, H4, L1, L3, H4, L1, L3, L5, H4, L1, L3, H2, L5, SC, L6, H4, L5, H2, H4, L1, L3, L5, H4, L1, L3, H4, L1, L3, L5, H4, L1, L3, H4, L1, L3, L5, H4, L1, L3, H2, L5, SC, L6, H4, L5, H2, H4, L1, L3, L5, H4, L1, L5, H2, H4, L1, L3 });
            ReelStrips_FG1[2].AddRange(new[] { H4, H3, L3, H4, L2, L5, H5, L6, WILD, L5, L5, L6, L1, H3, L6, H3, L2, L1, L2, H2, L5, H2, L5, L1, L2, L5, L2, H3, H1, H3, L4, L5, L6, L3, L4, L5, L1, L2, H3, WILD, L3, L1, L3, L5, L6, L3, L5, H1, L4, L3, H5, L6, L5, L4, L4, L3, L1, L2, L3, H3, H2, L4, L5, SC, L5, L1, L2, L3, L4, L3, SC, H5, L2, L2, L4, L5, H5, H1, L1, L1, L2, H5, L5, H3, L3, L1, H4, H4, SC, L3, L6, H4, L2, L3, H2, L5, L6, H5, L4, L3, L1, L2, L3, H3, H3, L1, L6, SC, H4, H4, H5, L5, H5, H4, L2, L3, H2, H5, L5, L6, L4, L3, L2, L1, L5, L6, L5, H2, L3, H5, H4, L6, L3, L3, L4, L4, L3, L3, L3, L4, L4, L4 });
            ReelStrips_FG1[3].AddRange(new[] { H2, H3, L3, H5, L2, L5, L6, L6, WILD, L5, L5, L6, L1, L1, L6, H3, L2, L1, L2, H2, L5, H2, L5, L1, L2, L5, L2, H2, H5, H4, L4, L5, L6, L3, L4, L5, L1, L2, H3, H2, L3, L1, L3, L5, L6, H5, WILD, L2, L4, L3, H5, L6, L5, L4, L4, L3, L1, L2, L3, H3, L3, L4, L5, SC, L6, L1, L2, L3, L4, L3, SC, L3, L2, L2, L4, L5, H5, H4, L1, L1, L2, H5, L5, H4, L3, L1, H4, H4, SC, L3, L6, H4, L2, L3, H2, L5, L6, H5, L4, L3, L1, L2, L3, H3, H3, L1, L6, SC, H4, H4, H5, L5, H5, H4, L2, L3, H2, H5, L5, L6, L4, L3, L2, L1, L5, L6, L5, H2, L3, H5, H4, L6, L3, L3, L4, L4, L3, L3, L3, L4, L4, L4 });
            ReelStrips_FG1[4].AddRange(new[] { H5, H3, L3, H4, L2, L5, L6, L6, WILD, L5, L5, H3, L1, L1, L6, H3, L2, L3, L2, H2, L5, H2, L5, L1, L2, L5, L2, L2, L1, H5, L2, L5, L6, L3, L4, L5, H1, L2, H3, H2, L3, L1, L3, L5, L6, H5, WILD, L2, L4, L3, H5, L6, L5, L4, H4, L3, L1, L2, L3, H3, L3, L4, L5, SC, H3, L1, L2, L3, L4, L3, SC, L3, H5, L2, L4, L5, H5, H4, L1, L1, L2, H5, L5, H2, L3, L1, H4, H4, SC, L3, L6, H4, H1, L3, H2, L5, L6, H5, L4, L3, L1, L2, L3, H3, H3, L1, L6, SC, H4, H4, H5, L5, H5, H4, L2, L3, H2, H5, L5, L6, L4, L3, L2, L1, L5, L6, L5, H2, L3, H5, H4, L6, L3, L3, L4, L4, L3, L3, L3, L4, L4, L4 });
            ReelStrips_FG1[5].AddRange(new[] { H2, H3, L3, H3, L2, L5, L6, L6, H5, L5, L5, L6, L1, L1, L6, H3, L2, L1, L2, H2, L5, H2, L5, L1, L2, L5, L2, L3, L2, L2, L4, L5, L6, L3, L4, L5, L1, L2, H3, H2, L3, L1, L3, L5, L6, H5, L5, L2, L4, L3, H5, L6, L5, L4, L4, L3, L1, L2, L3, H3, L3, L4, L5, SC, L2, L1, L2, L3, L4, L3, SC, L3, L2, L2, L4, L5, H5, H4, L1, L1, L2, H5, L5, H2, L3, L1, H4, H4, SC, L3, L6, H4, L2, L3, H2, L5, L6, H5, L4, L3, L1, L2, L3, H3, H3, L1, L6, SC, H4, H4, H5, L5, H5, H4, L2, L3, H2, H5, L5, L6, L4, L3, L2, L1, L5, L6, L5, H2, L3, H5, H4, L6, L3, L3, L4, L4, L3, L3, L3, L4, L4, L4 });

        }
        private void InitReelStrips_FG2()
        {
            int WILD = (int)Symbols.WD;
            int H1 = (int)Symbols.H1;
            int H2 = (int)Symbols.H2;
            int H3 = (int)Symbols.H3;
            int H4 = (int)Symbols.H4;
            int H5 = (int)Symbols.H5;
            int L1 = (int)Symbols.L1;
            int L2 = (int)Symbols.L2;
            int L3 = (int)Symbols.L3;
            int L4 = (int)Symbols.L4;
            int L5 = (int)Symbols.L5;
            int L6 = (int)Symbols.L6;
            int SC = (int)Symbols.SC;

            ReelStrips_FG2[0].AddRange(new[] { H1, H2, L3, L4, L3, L2, L1, H2, H3, H4, L1, H4, L5, H5, L5, L6, H4, L5, H2, H4, L1, L3, L5, H4, L1, L3, H2, L5, SC, L6, H4, L5, H2, H4, L1, L3, L5, H4, L1, L3, H2, L5, L3, H4, L1, L3, H2, L5, SC, L6, H1, H1, H2, H4, L1, L3, L5, H4, L1, L3, H4, L1, L3, L5, H4, L1, L3, H2, L5, L1, L6, H4, L5, H2, H4, L1, L3, L5, H4, L1, L3, H2, L5, SC, H2, L5, H4, L1, L3, H4, L1, L3, L5, H4, L1, L3, H2, L5, SC, L6, H4, L5, H2, H4, L1, L3, L5, H4, L1, L3, H4, L1, L3, L5, H4, L1, L3, H4, L1, L3, L5, H4, L1, L3, H2, L5, SC, L6, H4, L5, H2, H4, L1, L3, L5, H4, L1, L5, H2, H4, L1, L3 });
            ReelStrips_FG2[1].AddRange(new[] { H3, WILD, L2, L5, L2, L3, H5, H2, WILD, H3, H5, H3, L4, H4, SC, L6, H3, L4, H2, H3, H5, L2, L4, WILD, H5, L2, H2, L4, WILD, H2, H3, L4, H2, H3, H5, L2, L4, H3, H5, L2, H2, L4, SC, H3, H5, L2, H2, L4, H1, H1, H3, L4, H2, H3, H5, L2, L4, H3, H5, WILD, H3, H5, L2, L4, H3, H5, L2, WILD, L4, L2, L6, H3, L4, H2, H3, H5, L2, WILD, H3, H5, L2, WILD, H2, SC, H3, L4, H3, H5, L2, H3, H5, L2, L4, H3, H5, WILD, H2, L4, SC, L6, H3, L4, H2, H3, H5, L2, L4, H3, H5, L2, H3, H5, L2, L4, WILD, H5, L2, H3, H5, L2, L4, H3, H5, L2, H2, L4, SC, L6, H3, L4, H2, WILD, H5, L2, L4, H3, H5, L4, H2, H3, H5, L2 });
            ReelStrips_FG2[2].AddRange(new[] { H4, WILD, L3, L1, L2, L5, L6, L6, WILD, L5, L5, L6, L1, H5, L6, H3, L2, L1, L2, H3, L5, H2, L5, WILD, L2, L5, L2, L3, WILD, L2, H3, L5, L6, WILD, L4, L5, L1, L2, H3, WILD, L3, L1, L3, L5, L6, H5, L5, L2, L4, L3, H1, L6, L5, L4, L4, L3, L1, L2, L3, H3, WILD, L4, L5, H2, L2, L1, WILD, L3, L4, L3, L5, L3, L2, L2, L4, L5, WILD, H4, L1, L1, WILD, H5, L5, H2, L3, L1, H4, H4, SC, L3, L6, H4, L2, L3, WILD, L5, L6, H5, L4, L3, L1, L2, L3, H3, H3, L1, L6, SC, H4, H4, H5, L5, H5, WILD, L2, L3, H2, H5, L5, L6, L4, L3, L2, L1, L5, L6, L5, H2, L3, H5, WILD, L6, L3, L3, L4, L4, L3, L3, L3, L4, L4, L4 });
            ReelStrips_FG2[3].AddRange(new[] { H5, WILD, L3, L2, L2, L5, L6, L6, WILD, L5, L5, L6, L1, H5, L6, H3, L2, L1, L2, WILD, L5, H2, L5, WILD, L2, L5, L2, H2, WILD, L2, H4, L5, L6, L3, L4, L5, L1, L2, H3, WILD, L3, L1, L3, L5, L6, H5, L5, L2, L4, L3, H1, L6, L5, L4, L4, L3, L1, L2, L3, H3, WILD, L4, L5, H3, L2, L1, WILD, L3, L4, L3, L6, L3, L2, L2, L4, L5, WILD, H4, L1, L1, WILD, H5, L5, H2, L3, L1, H4, H4, SC, L3, L6, H4, L2, L3, WILD, L5, L6, H5, L4, L3, L1, L2, L3, H3, H3, L1, L6, SC, H4, H4, H5, L5, H5, WILD, L2, L3, H2, H5, L5, L6, L4, L3, L2, L1, L5, L6, L5, H2, L3, H5, WILD, L6, L3, L3, L4, WILD, L3, L3, L3, L4, L4, L4 });
            ReelStrips_FG2[4].AddRange(new[] { H3, H3, L3, L4, L2, L5, L6, L6, WILD, L5, L5, L6, L1, H2, L6, H3, L2, L3, L2, WILD, L5, H2, L5, WILD, L2, L5, L2, L2, WILD, L2, H5, L5, L6, L3, L4, L5, L1, L2, H3, WILD, L3, L1, L3, L5, L6, H5, L5, L2, L4, L3, H1, L6, L5, L4, L4, L3, L1, L2, L3, H3, WILD, L4, L5, L3, L2, L1, L2, WILD, L4, L3, L2, L3, L2, L2, L4, L5, H5, WILD, L1, L1, L2, WILD, L5, H2, L3, L1, H4, H4, SC, L3, L6, H4, L2, L3, H2, WILD, L6, H5, L4, L3, L1, L2, L3, H3, H3, L1, L6, SC, H4, H4, H5, L5, H5, WILD, L2, L3, H2, H5, L5, L6, L4, L3, L2, L1, L5, L6, L5, H2, L3, H5, H4, WILD, L3, L3, L4, L4, WILD, L3, L3, L4, L4, L4 });
            ReelStrips_FG2[5].AddRange(new[] { H2, H3, L3, L5, L2, L5, L6, L6, H5, L5, L5, L6, L1, L1, L6, H3, L2, L1, L2, H2, L5, H2, L5, L1, L2, L5, L2, L3, H1, L2, L4, L5, L6, L3, L4, L5, L1, L2, H3, H2, L3, L1, L3, L5, L6, H5, L5, L2, L4, L3, H5, L6, L5, H1, L4, L3, L1, L2, L3, H3, L3, L4, L5, L6, L2, L1, L2, L3, L4, L3, L1, L3, L2, L2, L4, L5, H5, H4, L1, L1, L2, H5, L5, H4, L3, H2, H4, H4, SC, L3, L6, H4, L2, L3, H2, L5, L6, H5, L4, L3, L1, L2, L3, H3, H3, L1, L6, SC, H4, H4, H5, L5, H5, H4, L2, L3, H2, H5, L5, L6, L4, L3, L2, L1, L5, L6, L5, H2, L3, H5, H4, L6, L3, L3, L4, L4, L3, L3, L3, L4, L4, L4 });

        }
        private void InitReelStrips_FG3()
        {
            int WILD = (int)Symbols.WD;
            int H1 = (int)Symbols.H1;
            int H2 = (int)Symbols.H2;
            int H3 = (int)Symbols.H3;
            int H4 = (int)Symbols.H4;
            int H5 = (int)Symbols.H5;
            int L1 = (int)Symbols.L1;
            int L2 = (int)Symbols.L2;
            int L3 = (int)Symbols.L3;
            int L4 = (int)Symbols.L4;
            int L5 = (int)Symbols.L5;
            int L6 = (int)Symbols.L6;
            int SC = (int)Symbols.SC;

            ReelStrips_FG3[0].AddRange(new[] { H1, H1, L3, SC, L2, L5, L6, L6, H1, L5, L5, L6, L1, L1, L6, H3, L2, L1, L2, H2, L5, H2, L5, L1, L2, L5, L2, L2, H2, L2, L4, L5, L6, L3, L4, L5, L1, L2, H3, H2, L3, L1, L3, H1, L6, H5, L5, L2, L4, L3, H5, L6, L5, L4, L4, H1, L1, L2, L3, H3, L3, L4, L5, H2, L2, L1, L2, L3, L4, L3, SC, L3, L2, L2, L4, L5, H5, H3, L1, L1, L2, H5, L5, H1, L3, L1, L6, H5, SC, L3, L6, L6, L2, L3, H2, L5, L6, H5, L4, L3, L1, L2, L3, H3, H3, L1, L6, SC, H5, H4, H5, L5, H5, H3, L2, L3, H2, H5, L5, L6, L4, L3, L2, L1, L5, L6, L5, H2, L3, H5, L5, L6, L3, L3, L4, L4, L3, L3, L3, L4, L4, L4 });
            ReelStrips_FG3[1].AddRange(new[] { H1, H1, L3, SC, L2, L5, L6, L6, WILD, L5, L5, L6, L1, L1, L6, H3, L2, L1, L2, WILD, L5, H2, L5, L1, L2, L5, H2, L1, L4, L2, L4, L5, L6, L3, L4, L5, L1, L2, H5, H2, L3, L1, L3, L5, L6, H5, L5, H3, L4, L3, H5, L6, L5, L4, H1, L3, L1, L2, L3, L5, H1, L4, L5, H3, L2, L1, L2, L3, L4, L3, SC, L3, L2, L2, L4, L5, H5, H4, L1, L1, L2, H5, L5, H1, L3, L1, H4, H4, SC, L3, L6, H4, L2, L3, H2, L5, L6, H2, L4, L3, L1, L2, L3, H4, H5, L1, L6, SC, H4, H4, H5, L5, H5, H4, L2, L3, H2, H2, L5, L6, L4, L3, L2, L1, L5, L6, L5, H2, L3, H5, H4, L6, L3, L3, L4, L4, L3, L3, L3, L4, L4, L4 });
            ReelStrips_FG3[2].AddRange(new[] { H1, H1, L3, SC, L2, L5, L6, L6, WILD, L5, L5, L6, L1, L1, L6, H3, L2, L1, L2, H2, L5, H2, L5, L1, L2, L5, H3, H3, L5, L2, L4, L5, L6, L3, L4, L5, L1, L2, H3, L2, L3, L1, L3, L5, L6, H5, L5, H4, L4, L3, H5, L6, L5, L4, L4, H1, L1, L2, L3, H2, L3, L4, L5, H4, L2, L1, L2, L3, L4, L3, SC, L3, L2, L2, L4, L5, H5, H4, L1, H4, L2, H5, H1, H4, L3, L1, H4, H4, SC, L3, L6, H4, L2, L3, H2, L5, L6, H3, L4, L3, L1, L2, L3, H3, H3, L1, L6, SC, H4, H4, H5, L5, H5, H4, L2, L3, H2, H3, L5, L6, L4, L3, L2, L1, L5, L6, L5, H2, L3, H5, H4, L6, L3, L3, L4, L4, L3, L3, L3, L4, L4, L4 });
            ReelStrips_FG3[3].AddRange(new[] { H1, H1, L3, SC, L2, L5, L6, L6, WILD, L5, L5, L6, L1, L1, L6, H3, L2, L1, L2, H2, L5, H2, L5, L1, L2, L5, H4, H2, L5, L2, L4, L5, L6, L3, L4, L5, L1, L2, H3, L4, L3, L1, L3, L5, L6, H5, L5, H5, L4, L3, H5, L6, L5, L4, L4, H1, L1, L2, L3, H3, L3, L4, L5, H5, L2, L1, L2, L3, L4, L3, SC, L3, L2, L2, L4, L5, H5, H4, L1, H5, L2, H5, H1, H4, L3, L1, H4, H4, SC, L3, L6, H4, L2, L3, H2, L5, L6, H4, L4, L3, L1, L2, L3, H3, H3, L1, L6, SC, H4, H4, H5, L5, H5, H4, L2, L3, H2, H4, L5, L6, L4, L3, L2, L1, L5, L6, L5, H2, L3, H5, H4, L6, L3, L3, L4, L4, L3, L3, L3, L4, L4, L4 });
            ReelStrips_FG3[4].AddRange(new[] { H1, H1, L3, SC, L2, L5, L6, L6, WILD, L5, L5, L6, L1, L1, L6, H3, L2, L3, L2, H2, L5, H2, L5, L1, L2, L5, H5, L2, L2, L5, L4, L5, L6, L3, L4, L5, L1, L2, H3, L6, L3, L1, L3, L5, L6, H5, L5, L6, L4, L3, H5, L6, L5, L4, L4, H1, L1, L2, L3, H4, L3, L4, L5, L1, L2, L1, L2, L3, L4, L3, SC, L3, L2, L2, L4, L5, H5, H4, L1, H1, L2, H5, H1, H4, L3, L1, H4, H4, SC, L3, L6, H4, L2, L3, H2, L5, L6, H1, L4, L3, L1, L2, L3, H3, H3, L1, L6, SC, H4, H4, H5, L5, H5, H4, L2, L3, H2, H5, L5, L6, L4, L3, L2, L1, L5, L6, L5, H2, L3, H5, H4, L6, L3, L3, L4, L4, L3, L3, L3, L4, L4, L4 });
            ReelStrips_FG3[5].AddRange(new[] { H1, H1, L3, SC, L2, L5, L6, L6, H1, L5, L5, L6, L1, L1, L6, H3, L2, L1, L2, H2, L5, H2, L5, L1, L2, L5, L2, L3, L3, L2, L4, L5, L6, L3, L4, L5, L1, L2, H3, H2, L3, L1, L3, L5, L6, H5, L5, L2, L4, L3, H5, L6, L5, L4, L4, H1, L1, L2, L3, H3, L3, L4, L5, L2, L2, L1, L2, L3, L4, L3, SC, L3, L2, L2, L4, L5, H5, H4, L1, L1, L2, H5, L5, H1, L3, L1, H4, H4, SC, L3, L6, H4, L2, L3, H2, L5, L6, H5, L4, L3, L1, L2, L3, H3, H3, L1, L6, SC, H4, H4, H5, L5, H5, H4, L2, L3, H2, H5, L5, L6, L4, L3, L2, L1, L5, L6, L5, H2, L3, H5, H4, L6, L3, L3, L4, L4, L3, L3, L3, L4, L4, L4 });
        }
        private void InitHorizontalReelBG()
        {
            int WILD = (int)Symbols.WD;
            int H1 = (int)Symbols.H1;
            int H2 = (int)Symbols.H2;
            int H3 = (int)Symbols.H3;
            int H4 = (int)Symbols.H4;
            int H5 = (int)Symbols.H5;
            int L1 = (int)Symbols.L1;
            int L2 = (int)Symbols.L2;
            int L3 = (int)Symbols.L3;
            int L4 = (int)Symbols.L4;
            int L5 = (int)Symbols.L5;
            int L6 = (int)Symbols.L6;
            int SC = (int)Symbols.SC;
            HorizontalReelBG.AddRange(new[] { L2, H3, L3, SC, L2, L5, L6, L6, WILD, L5, L5, L6, L1, L1, L6, H3, L2, L1, L2, H2, L5, H2, L5, L1, L2, L5, L2, H1, SC, L2, L4, L5, L6, L3, L4, L5, L1, L2, H3, H1, L3, L1, L3, L5, L6, H5, L5, L2, L4, L3, H5, L6, L5, L4, L4, L3, L1, L2, L3, H3, L3, L4, L5, SC, L2, L1, L2, L3, L4, L3, SC, L3, L2, L2, L4, L5, H5, H4, L1, L1, L2, H5, L5, H4, L3, L1, H4, H4, SC, L3, L6, H4, L2, L3, H2, L5, L6, H5, L4, L3, L1, L2, L3, H3, H3, L1, L6, SC, H4, H4, H5, L5, H5, H4, L2, L3, H2, H5, L5, L6, L4, L3, L2, L1, L5, L6, L5, H2, L3, H5, H4, L6, L3, L3, L4, L4, L3, L3, L3, L4, L4, L4 });

        }
        private void InitHorizontalReelFG()
        {
            int WILD = (int)Symbols.WD;
            int H1 = (int)Symbols.H1;
            int H2 = (int)Symbols.H2;
            int H3 = (int)Symbols.H3;
            int H4 = (int)Symbols.H4;
            int H5 = (int)Symbols.H5;
            int L1 = (int)Symbols.L1;
            int L2 = (int)Symbols.L2;
            int L3 = (int)Symbols.L3;
            int L4 = (int)Symbols.L4;
            int L5 = (int)Symbols.L5;
            int L6 = (int)Symbols.L6;
            int SC = (int)Symbols.SC;
            HorizontalReelFG.AddRange(new[] { L2, H3, L3, SC, L2, L5, L6, L6, WILD, L5, L5, L6, L1, L1, L6, H3, L2, L1, L2, H2, L5, H2, L5, L1, L2, L5, L2, H1, SC, L2, L4, L5, L6, L3, WILD, L5, L1, L2, H3, H1, L3, L1, L3, L5, L6, H5, L5, L2, L4, L3, H5, L6, L5, L4, L4, L3, L1, L2, L3, H3, L3, L4, L5, SC, L2, L1, L2, L3, L4, L3, SC, L3, L2, L2, L4, L5, H5, H4, L1, L1, L2, H5, L5, H4, L3, L1, H4, H4, SC, L3, L6, H4, L2, L3, H2, L5, L6, H5, L4, L3, L1, L2, L3, H3, H3, L1, L6, SC, H4, H4, H5, L5, H5, H4, L2, L3, H2, H5, L5, L6, L4, L3, L2, L1, L5, L6, L5, H2, L3, H5, H4, L6, L3, L3, L4, L4, L3, L3, L3, L4, L4, L4 });

        }
    }
}
