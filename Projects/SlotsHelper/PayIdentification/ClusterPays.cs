namespace SlotsHelper.PayIdentification
{
    public class ClusterPays
    {
        public ClusterPayResult ClusterFind(int sym, int wild, int[][] ReelWindow, int[][] VisitCount, int reel, int row, int NumReels, int NumRows, int maxClusterLength)
        {
            ClusterPayResult result = new ClusterPayResult
            {
                clusterindices = new List<int>(),
                clusterlength = 0
            };
            FindClusterIndices(reel, row);
            void FindClusterIndices(int reel, int row)
            {
                result.clusterindices.Add(NumReels * row + reel);
                VisitCount[reel][row] = sym;
                result.clusterlength++;
                if (reel > 0)
                    if ((ReelWindow[reel - 1][row] == sym || ReelWindow[reel - 1][row] == wild) && VisitCount[reel - 1][row] == 0)
                        FindClusterIndices(reel - 1, row);
                if (reel < NumReels - 1)
                    if ((ReelWindow[reel + 1][row] == sym || ReelWindow[reel + 1][row] == wild) && VisitCount[reel + 1][row] == 0)
                        FindClusterIndices(reel + 1, row);
                if (row > 0)
                    if ((ReelWindow[reel][row - 1] == sym || ReelWindow[reel][row - 1] == wild) && VisitCount[reel][row - 1] == 0)
                        FindClusterIndices(reel, row - 1);
                if (row < NumRows - 1)
                    if ((ReelWindow[reel][row + 1] == sym || ReelWindow[reel][row + 1] == wild) && VisitCount[reel][row + 1] == 0)
                        FindClusterIndices(reel, row + 1);
            }
            if (result.clusterlength >= maxClusterLength)
                result.clusterlength = maxClusterLength;
            return result;
        }
    }
    public struct ClusterPayResult
    {
        public int clusterlength;
        public List<int> clusterindices;
    }
}
