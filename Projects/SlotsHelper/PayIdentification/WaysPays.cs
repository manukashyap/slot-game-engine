namespace SlotsHelper.PayIdentification
{
    public class WaysPays
    {
        public WaysPaysResult WaysPaysLtoR(int sym, int[,] SymCount, int[] WildReelCount, int NumReels)
        {
            WaysPaysResult result=new WaysPaysResult();
            result.TotalWays = 1;
            result.OAK = 0;
            for (int i = 0; i < NumReels; i++)
            {
                if (SymCount[sym, i] + WildReelCount[i] > 0)
                {
                    result.TotalWays *= (SymCount[sym, i] + WildReelCount[i]);
                    result.OAK++;
                }
                else break;
            }
            return result;
        }
        public WaysPaysResult WaysPaysRtoL(int sym, int[,] SymCount, int[] WildReelCount, int NumReels)
        {
            WaysPaysResult result = new WaysPaysResult();
            result.TotalWays = 1;
            result.OAK = 0;
            for (int i = NumReels-1; i >=0; i--)
            {
                if (SymCount[sym, i] + WildReelCount[i] > 0)
                {
                    result.TotalWays *= (SymCount[sym, i] + WildReelCount[i]);
                    result.OAK++;
                }
                else break;
            }
            return result;
        }
    }
    public struct WaysPaysResult
    {
        public int OAK;
        public int TotalWays;
    }
}
