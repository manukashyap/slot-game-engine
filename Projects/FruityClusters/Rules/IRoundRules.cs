using FruityClusters.Round;

namespace FruityClusters.Rules
{
    public interface IRoundRules
    {
        public RoundResult CreateResult(RoundRequest request);
        public void GenerateWindow(RoundResult result, RoundContext context);
        public void EvaluatePays(RoundResult result, RoundContext context);
        public void ResetForCascade(RoundResult result);
        public void CheckTriggers(RoundResult result, RoundContext context);
    }
}
