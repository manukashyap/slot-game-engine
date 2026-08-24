namespace SlotsHelper.Counters
{
    public class ReelSymbolCounter
    {
        public int pictureCount(int[][] ReelWindow, int reel, int sym, int NumRows)
        {
            int count = 0;
            for (int j = 0; j < NumRows; j++)
                if (ReelWindow[reel][j] == sym)
                    count++;
            return count;
        }
    }
}
