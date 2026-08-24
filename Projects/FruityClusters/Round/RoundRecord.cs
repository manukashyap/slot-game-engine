using FruityClusters.FreeSpins;
using System;
using System.Collections.Generic;
using System.Text;

namespace FruityClusters.Round
{
    public class RoundRecord
    {
        public RoundResult Round { get; set; } = null!;
        public FreeSpinsResult? FreeSpins { get; set; }
        public int FeatureWin {  get; set; }
        public int TotalWin { get; set; }
        public bool Capped { get; set; }
        public int[][] SymbolClusterWins { get; set; } = null!;
        public int CascadeCount { get; set; }
    }
}
