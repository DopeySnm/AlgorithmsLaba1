using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorithmsLaba1
{
    class MulEleents : ArrayAlgorithms, IAlgorithms
    {
        private int[] Data { get; set; }
        public MulEleents(int[] data)
        {
            this.Data = data;
        }
        public MulEleents()
        {

        }
        public override void GetData(int[] data)
        {
            this.Data = data;
        }
        public void Run()
        {
            ulong sum = 0;
            for (int i = 0; i < Data.Length; i++)
            {
                sum *= (ulong)Data[i];
            }
        }
    }
}
