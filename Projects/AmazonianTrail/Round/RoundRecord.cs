using AmazonianTrail.FreeSpins;
using System;
using System.Collections.Generic;
using System.Text;

namespace AmazonianTrail.Round
{
    public class RoundRecord
    {
        public RoundResult Round { get; set; } = null!;
        public FreeSpinsResult? FreeSpins { get; set; }
        public int FeatureWin { get; set; }
        public int TotalWin { get; set; }
        public bool Capped { get; set; }
        public int[][] SymbolWaysWins { get; set; } = null!;
        public int CascadeCount { get; set; }
    }
}
