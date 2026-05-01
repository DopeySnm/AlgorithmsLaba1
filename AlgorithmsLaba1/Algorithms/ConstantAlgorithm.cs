using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorithmsLaba1
{
    class ConstantAlgorithm : ArrayAlgorithms, IAlgorithms
    {
        private int[] Data;
        public ConstantAlgorithm(int[] data)
        {
            this.Data = data;
        }
        public ConstantAlgorithm()
        {

        }
        public override void GetData(int[] data)
        {
            this.Data = data;
        }
        public void Run()
        {
            for (int i = 0; i < 10000; i++)
            {
                for (int k = 0; k < 100; k++)
                {
                    int startArray = Data[0];
                }
            }
        }
    }
}
