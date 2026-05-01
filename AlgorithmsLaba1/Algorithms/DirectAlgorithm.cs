using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorithmsLaba1
{
    class DirectAlgorithm : ArrayAlgorithms, IAlgorithms
    {
        private int[] data;
        public DirectAlgorithm(int[] data)
        {
            this.data = data;
        }
        public DirectAlgorithm()
        {

        }
        public override void GetData(int[] data)
        {
            this.data = data;
        }
        public double Direct()
        {
            double x = 1.5;
            double result = 0;

            for (int k = 1; k < data.Length + 1; k++)
            {
                result += data[k - 1] * Math.Pow(x, k - 1);
            }

            return result;
        }

        public void Run()
        {
            Direct();
        }
    }
}
