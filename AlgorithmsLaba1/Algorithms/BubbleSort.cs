using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorithmsLaba1
{
    class BubbleSort : ArrayAlgorithms, IAlgorithms
    {
        private int[] Data { get; set; }
        public BubbleSort(int[] data)
        {
            this.Data = data;
        }
        public BubbleSort()
        {

        }
        public override void GetData(int[] data)
        {
            this.Data = data;
        }
        public void Run()
        {
            var count = Data.Length;
            for (int i = 0; i < count; i++)
            {
                for (int j = 0; j < count - 1 - i; j++)
                {
                    var a = Data[j];
                    var b = Data[j + 1];
                    if (a.CompareTo(b).Equals(1))
                    {
                        Swop(j, j + 1);
                    }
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
