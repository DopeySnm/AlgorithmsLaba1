using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorithmsLaba1
{
    class CombSort : ArrayAlgorithms, IAlgorithms
    {
        private int[] Data;
        public CombSort(int[] data)
        {
            this.Data = data;
        }
        public CombSort()
        {

        }
        public override void GetData(int[] data)
        {
            this.Data = data;
        }
        public void Run()
        {
            double gap = Data.Length;
            bool swaps = true;
            while (gap > 1 || swaps)
            {
                gap /= 1.247330950103979;
                if (gap < 1) { gap = 1; }
                int i = 0;
                swaps = false;
                while (i + gap < Data.Length)
                {
                    int igap = i + (int)gap;
                    if (Data[i] > Data[igap])
                    {
                        Swop(i, igap);
                        swaps = true;
                    }
                    i++;
                }
            }
        }
        private void Swop(int positionA, int positionB)
        {
            if (positionA < Data.Length && positionB < Data.Length)
            {
                var temp = Data[positionA];
                Data[positionA] = Data[positionB];
                Data[positionB] = temp;
            }
        }
    }
}
