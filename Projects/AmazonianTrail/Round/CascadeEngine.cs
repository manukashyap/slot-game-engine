using AmazonianTrail.ConfigHandler;
using AmazonianTrail.Rules;
using AmazonianTrail.WindowHandler;
using System;
using System.Collections.Generic;
using System.Text;

namespace AmazonianTrail.Round
{
    public class CascadeEngine
    {
        private readonly GameConfig config;
        private readonly RoundContext context;
        private readonly IRoundRules rules;
        private readonly CascadeCollapser collapser;
        private readonly CascadeRefill refill;
        private readonly RoundFrameObserver? observer;
        public CascadeEngine(GameConfig _config, RoundContext _context, IRoundRules _rules, CascadeCollapser _collapser, CascadeRefill _refill, RoundFrameObserver? _observer)
        {
            config = _config;
            context = _context;
            rules = _rules;
            collapser = _collapser;
            refill = _refill;
            observer = _observer;
        }
        public RoundResult Round(RoundRequest request, int? multiplier=null, int? FreeSpinTotalWin=null, int? FreeSpinsPlayed=null, int? NumGamestoPlay=null)
        {
            var result = rules.CreateResult(request);
            if (result.Mode==RoundMode.FreeSpin)
            {
                result.multiplier = multiplier.Value;
                result.FreeSpinTotalWin = FreeSpinTotalWin.Value;
                result.FreeSpinsPlayed = FreeSpinsPlayed.Value;
                result.FreeSpinLeft = NumGamestoPlay.Value;
            }
            result.InitialSpin = false;
            result.claw = false;
            result.FinalScreen = false;
            rules.GenerateWindow(result, context);
            result.InitialSpin = true;
            rules.EvaluatePays(result, context);
            observer?.RecordFrames(result, config);
            result.CascadeEnd = false;
            while (result.CascadeContinue)
            {
                result.InitialSpin = false;
                result.CascadeContinue = false;
                result.CascadeCount++;
                collapser.Collapse(result, config, context);
                observer?.RecordFrames(result, config);
                refill.RefillWindow(result, config, context);
                rules.ResetForCascade(result);
                rules.EvaluatePays(result, context);
                observer?.RecordFrames(result, config);
            }
            rules.CheckTriggers(result, context);
            result.FinalScreen = true;
            result.CascadeEnd = true;
            observer?.RecordFrames(result, config);
            return result;
        }
    }
}
