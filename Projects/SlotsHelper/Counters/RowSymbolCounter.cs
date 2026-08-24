namespace SlotsHelper.Counters
{
    public class RowSymbolCounter
    {
        public int pictureCount(int[][]ReelWindow, int row, int sym, int NumReels)
        {
            int count = 0;
            for (int i = 0; i < NumReels; i++)
                if (ReelWindow[i][row] == sym)
                    count++;
            return count;
        }
    }
}
