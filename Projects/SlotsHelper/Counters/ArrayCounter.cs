using System;
using System.Collections.Generic;
using System.Text;

namespace SlotsHelper.Counters
{
    public class ArrayCounter
    {
        public int pictureCount(int[] Array, int sym)
        {
            int count = 0;
            for (int i = 0; i < Array.Length; i++)
                if (Array[i] == sym)
                    count++;
            return count;
        }
    }
}
