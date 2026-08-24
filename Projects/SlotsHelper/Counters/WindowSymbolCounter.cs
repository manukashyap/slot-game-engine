namespace SlotsHelper.Counters
{
    public class WindowSymbolCounter
    {
        public int pictureCount(int[][] ReelWindow, int NumReels, int[] NumRows, int sym)
        {
            int count = 0;
            for (int i = 0; i < NumReels; i++)
                for (int j = 0; j < NumRows[i]; j++)
                    if (ReelWindow[i][j] == sym)
                        count++;
            return count;
        }
    }
}
