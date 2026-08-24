namespace SlotsHelper.PayIdentification
{
    public class LinePays
    {
        public LinePayResult CalcLeftLine(int[]PayLine, int wild, int FirstPayingSymbol, int LastPayingSymbol )
        {
            LinePayResult result = new LinePayResult();
            int main = -1;
            int sym = PayLine[0];
            result.linelength = 0;
            for (int i = 0; i < PayLine.Length; i++)
            {
                if (PayLine[i] > wild && PayLine[i] <= LastPayingSymbol)
                    main = PayLine[i];
                else
                    break;
            }
            result.sym = main;
            if(main==-1)
            {
                result.sym=PayLine[0];
                return result;
            }
            for (int i = 0; i < PayLine.Length; i++)
            {
                if (PayLine[i] == main || PayLine[i] == wild)
                    result.linelength++;
                else
                    break;
            }

            return result;
        }
        public LinePayResult CalcLeftWild(int[]PayLine, int wild)
        {
            LinePayResult result=new LinePayResult();
            result.sym = wild;
            result.linelength = 0;
            for(int i=0; i<PayLine.Length; i++)
            {
                if (PayLine[i] == wild)
                    result.linelength++;
                else
                    break;
            }
            return result;
        }
        public LinePayResult CalcRightLine(int[] PayLine, int wild, int FirstPayingSymbol, int LastPayingSymbol)
        {
            LinePayResult result = new LinePayResult();
            int main = -1;
            int sym = PayLine[0];
            result.linelength = 0;
            for (int i = PayLine.Length-1; i >= 0; i--)
            {
                if (PayLine[i] > wild && PayLine[i] <= LastPayingSymbol)
                    main = PayLine[i];
                else
                    break;
            }
            result.sym = main;
            if (main == -1)
            {
                result.sym = PayLine[0];
                return result;
            }
            for (int i = PayLine.Length; i >=0; i--)
            {
                if (PayLine[i] == main || PayLine[i] == wild)
                    result.linelength++;
                else
                    break;
            }

            return result;
        }
        public LinePayResult CalcRightWild(int[] PayLine, int wild)
        {
            LinePayResult result = new LinePayResult();
            result.sym = wild;
            result.linelength = 0;
            for (int i = PayLine.Length; i >= 0; i--)
            {
                if (PayLine[i] == wild)
                    result.linelength++;
                else
                    break;
            }
            return result;
        }




    }
    public struct LinePayResult
    {
        public int sym;
        public int linelength;
    }
}
