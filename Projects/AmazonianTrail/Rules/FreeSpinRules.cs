using AmazonianTrail.ConfigHandler;
using AmazonianTrail.FreeSpins;
using AmazonianTrail.ProfileHandler;
using AmazonianTrail.Round;
using AmazonianTrail.WindowHandler;
using SlotsHelper.Counters;
using SlotsHelper.PayIdentification;
using System;
using System.Collections.Generic;
using System.Text;

namespace AmazonianTrail.Rules
{
    public class FreeSpinRules : IRoundRules
    {
        private readonly GameConfig config;
        private readonly IGameProfile profile;
        private readonly WaysPays waysEvaluator;
        public FreeSpinRules(GameConfig _config, IGameProfile _profile, WaysPays _waysEvaluator)
        {
            config = _config;
            profile = _profile;
            waysEvaluator = _waysEvaluator;
        }
        ReelWindowGenerator generator = new ReelWindowGenerator();
        WindowSymbolCounter counter = new WindowSymbolCounter();

        public RoundResult CreateResult(RoundRequest request)
        {
            return new RoundResult
            {
                Bet = request.Bet,
                Mode = request.Mode,
            };
        }
        public void GenerateWindow(RoundResult result, RoundContext context)
        {
            result.SymbolSizeWindow = new int[config.NumReels][];
            result.WinReelWindow = new int[config.NumReels][];
            result.HorizontalWinCells = new int[config.NumReels - 2];
            result.SymbolWinValues = new int[config.NumReels][];
            result.FrameWindow = new int[config.NumReels][];
            result.NumRows=new int[config.NumReels];
            result.NumRows[0] = config.StartingNumRows[0];
            result.NumRows[5] = config.StartingNumRows[5];
            result.WinReelWindow[0] = new int[] { 0, 0, 0, 0, 0 };
            result.WinReelWindow[5] = new int[] { 0, 0, 0, 0, 0 };
            result.FrameWindow[0] = new int[] { 0, 0, 0, 0, 0 };
            result.FrameWindow[5] = new int[] { 0, 0, 0, 0, 0 };
            result.SymbolSizeWindow[0] = new int[] { 1, 1, 1, 1, 1 };
            result.SymbolSizeWindow[5] = new int[] { 1, 1, 1, 1, 1 };
            result.SymbolWinValues[0] = new int[] { 0, 0, 0, 0, 0 };
            result.SymbolWinValues[5] = new int[] { 0, 0, 0, 0, 0 };
            for (int i = 1; i < config.NumReels - 1; i++)
            {
                result.NumRows[i] = context.Rng.GetIndex(config.ReelHeightWeightsFG);
                result.SymbolSizeWindow[i] = new int[result.NumRows[i]];
                result.WinReelWindow[i] = new int[result.NumRows[i]];
                result.SymbolWinValues[i] = new int[result.NumRows[i]];
                result.FrameWindow[i] = new int[result.NumRows[i]];
                switch (result.NumRows[i])
                {
                    case 2:
                        {
                            int patternindex = context.Rng.Next(config.TwoSymbolReelPattern.Length);
                            for (int j = 0; j < result.NumRows[i]; j++)
                            {
                                result.SymbolSizeWindow[i][j] = config.TwoSymbolReelPattern[patternindex][j];
                                if (result.SymbolSizeWindow[i][j] > 1 && i > 0 && i < config.NumReels - 1)
                                    result.FrameWindow[i][j] = context.Rng.GetIndex(config.FrameWeight);
                            }
                            break;
                        }
                    case 3:
                        {
                            int patternindex = context.Rng.Next(config.ThreeSymbolReelPattern.Length);
                            for (int j = 0; j < result.NumRows[i]; j++)
                            {
                                result.SymbolSizeWindow[i][j] = config.ThreeSymbolReelPattern[i][j];
                                if (result.SymbolSizeWindow[i][j] > 1 && i > 0 && i < config.NumReels - 1)
                                    result.FrameWindow[i][j] = context.Rng.GetIndex(config.FrameWeight);
                            }
                            break;
                        }
                    case 4:
                        {
                            int patternindex = context.Rng.Next(config.FourSymbolReelPattern.Length);
                            for (int j = 0; j < result.NumRows[i]; j++)
                            {
                                result.SymbolSizeWindow[i][j] = config.FourSymbolReelPattern[patternindex][j];
                                if (result.SymbolSizeWindow[i][j] > 1 && i > 0 && i < config.NumReels - 1)
                                    result.FrameWindow[i][j] = context.Rng.GetIndex(config.FrameWeight);
                            }
                            break;
                        }
                    case 5:
                        {
                            int patternindex = context.Rng.Next(config.FiveSymbolReelPattern.Length);
                            for (int j = 0; j < result.NumRows[i]; j++)
                            {
                                result.SymbolSizeWindow[i][j] = config.FiveSymbolReelPattern[patternindex][j];
                                if (result.SymbolSizeWindow[i][j] > 1 && i > 0 && i < config.NumReels - 1)
                                    result.FrameWindow[i][j] = context.Rng.GetIndex(config.FrameWeight);
                            }
                            break;
                        }
                    default:
                        goto case 5;
                }
            }
            int profileindex = -1;
            profileindex = context.Rng.GetIndex(profile.FG_ReelSet_Weights_Normal);
            if (result.FreeSpinLeft <=3 && result.FreeSpinTotalWin < 25 * config.TotalBet)
                profileindex = context.Rng.GetIndex(profile.FG_ReelSet_Weights_Low_Wins);
            result.HorizontalReel = profile.HorizontalReelFG;
            List<int>[] ReelStrips = new List<int>[config.NumReels];
            int[] FG_Mystery_Weights = new int[config.LastPayingSymbol];
            if (profileindex == 0)
            {
                result.ReelStrips = profile.ReelStrips_FG1;
                Array.Copy(profile.MysteryWeights_FG1, FG_Mystery_Weights, profile.MysteryWeights_FG1.Length);
            }
            if (profileindex == 1)
            {
                result.ReelStrips = profile.ReelStrips_FG2;
                Array.Copy(profile.MysteryWeights_FG2, FG_Mystery_Weights, profile.MysteryWeights_FG2.Length);
            }
            if (profileindex == 2)
            {
                result.ReelStrips = profile.ReelStrips_FG3;
                Array.Copy(profile.MysteryWeights_FG3, FG_Mystery_Weights, profile.MysteryWeights_FG3.Length);
            }
            result.MysteryReplacer = config.FirstPayingSymbol + context.Rng.GetIndex(FG_Mystery_Weights);
            generator.WindowGenerator(result, context, config);
            result.SymbolWaysPays = new int[config.NumSymbols][];
            for (int i = 0; i < config.NumSymbols; i++)
                result.SymbolWaysPays[i] = new int[config.NumReels + 1];

        }
        public void EvaluatePays(RoundResult result, RoundContext context)
        {
            result.DisplayFrame = new int[config.NumReels][];
            result.WaysPayAmount = 0;
            for (int i = 0; i < config.NumReels; i++)
            {
                result.DisplayFrame[i] = new int[result.NumRows[i]];
                for (int j = 0; j < result.NumRows[i]; j++)
                    result.DisplayFrame[i][j] = result.FrameWindow[i][j];
            }
            int[,] symcount = new int[config.NumSymbols, config.NumReels];
            int[] WildReelCount = new int[config.NumReels];
            for (int i = 0; i < config.NumReels; i++)
            {
                WildReelCount[i] = 0;
                int[] horsymcount = new int[config.NumSymbols];
                for (int j = 0; j < result.NumRows[i]; j++)
                {
                    int sym = result.ReelWindow[i][j];
                    symcount[sym, i]++;
                    if (sym == config.WildSymbol)
                        WildReelCount[i]++;
                }
            }
            for (int i = 0; i < config.NumReels - 2; i++)
            {
                int sym = result.HorizontalReelDisplay[i];
                symcount[sym, i + 1]++;
                if (sym == config.WildSymbol)
                    WildReelCount[i + 1]++;
            }
            for (int sym = config.FirstPayingSymbol; sym <= config.LastPayingSymbol; sym++)
            {
                result.Ways = waysEvaluator.WaysPaysLtoR(sym, symcount, WildReelCount, config.NumReels);
                if (result.Ways.OAK >= 3)
                {
                    result.CascadeContinue = true;
                    result.WaysPayAmount += result.Ways.TotalWays * config.SymbolPays[sym - 1, result.Ways.OAK] * result.multiplier;
                    for (int i = 0; i < result.Ways.OAK; i++)
                    {
                        if (i > 0 && i < config.NumReels - 1)
                            if (result.HorizontalReelDisplay[i - 1] == sym || result.HorizontalReelDisplay[i - 1] == config.WildSymbol)
                                result.HorizontalWinCells[i - 1] = 1;
                        for (int j = 0; j < result.NumRows[i]; j++)
                        {
                            if (result.ReelWindow[i][j] == sym || result.ReelWindow[i][j] == config.WildSymbol)
                            {
                                result.WinReelWindow[i][j] = 1;
                                if (result.ReelWindow[i][j] != config.WildSymbol && result.FrameWindow[i][j] > 0)
                                    result.FrameWindow[i][j]++;
                            }
                        }
                    }
                    result.SymbolWaysPays[sym][result.Ways.OAK] = result.Ways.TotalWays;
                }
            }
            result.TotalWin += result.WaysPayAmount;
            result.FreeSpinTotalWin+= result.WaysPayAmount;
        }
        public void ResetForCascade(RoundResult result)
        {
            for (int i = 0; i < config.NumReels; i++)
            {
                result.WinReelWindow[i] = new int[result.NumRows[i]];
                if (i > 0 && i < config.NumReels - 1)
                    result.HorizontalWinCells[i-1] = 0;
                for (int j = 0; j < result.NumRows[i]; j++)
                    result.WinReelWindow[i][j] = 0;
            }
        }
        public void CheckTriggers(RoundResult result, RoundContext context)
        {
            int scattercount = counter.pictureCount(result.ReelWindow, config.NumReels, result.NumRows, config.ScatterSymbol);
            for (int i = 0; i < result.HorizontalReelDisplay.Length; i++)
                if (result.HorizontalReelDisplay[i] == config.ScatterSymbol)
                    scattercount++;
            if (scattercount >= config.ScatterTriggerThreshold)
            {
                result.ScattePayAmount += config.SymbolPays[config.ScatterSymbol - 1, config.NumReels];
                result.TotalWin += result.ScattePayAmount;
                result.FreeSpinTotalWin += result.ScattePayAmount;
                int spinsAwarded = config.BaseFreeSpinsAwarded + (scattercount - config.ScatterTriggerThreshold) * config.ExtraSpinsPerScatterAboveThreshold;
                result.FreeSpinsResult = new FreeSpinsResult
                {
                    SpinsAdded = spinsAwarded,
                    isRetrigger = true
                };
            }
        }
    }
}
