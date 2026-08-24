

using FruityClusters.ConfigHandler;
using FruityClusters.Rules;
using FruityClusters.WindowHandler;

namespace FruityClusters.Round
{
    public class CascadeEngine
    {
        private readonly GameConfig config;
        private readonly RoundContext context;
        private readonly IRoundRules rules;
        private readonly CascadeCollapser collapser;
        private readonly CascadeRefill refill;
        private readonly RoundFrameObserver? observer;
        public CascadeEngine(GameConfig _config, RoundContext _context, IRoundRules _rules, CascadeCollapser _collapser, CascadeRefill _refill, RoundFrameObserver? _observer=null)
        {
            config = _config;
            context = _context;
            rules = _rules;
            collapser = _collapser;
            refill = _refill;
            observer = _observer;
        }
        public RoundResult Round(RoundRequest request, int[][]? LockReelWindow=null, int? sessionwin=null, int? freespinsplayed=null, int? numgamestoplay=null)
        {
            var result = rules.CreateResult(request);
            if (LockReelWindow != null)
            {
                result.LockReelWindow = LockReelWindow;
                result.FreeSpinTotalWin = sessionwin.Value;
                result.FreeSpinsPlayed = freespinsplayed.Value;
                result.FreeSpinLeft = numgamestoplay.Value;
            }
            rules.GenerateWindow(result, context);
            rules.EvaluatePays(result, context);
            result.CascadeEnd = false;
            observer?.RecordFrames(result, config);
            while(result.CascadeContinue)
            {
                result.CascadeContinue = false;
                result.CascadeCount++;
                collapser.Collapse(result, config);
                refill.RefillWindow(result, config);
                rules.ResetForCascade(result);
                rules.EvaluatePays(result, context);
                observer?.RecordFrames(result, config);
            }
            rules.CheckTriggers(result, context);
            result.CascadeEnd=true;
            observer?.RecordFrames(result, config);
            if (LockReelWindow != null)
            {
                LockReelWindow = result.LockReelWindow;
            }
            return result;
        }
    }
}
