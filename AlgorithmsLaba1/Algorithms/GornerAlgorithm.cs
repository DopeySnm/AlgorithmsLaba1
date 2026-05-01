using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorithmsLaba1
{
    class GornerAlgorithm : ArrayAlgorithms, IAlgorithms
    {
        private int[] data;
        public GornerAlgorithm(int[] data)
        {
            this.data = data;
        }
        public GornerAlgorithm()
        {

        }
        public override void GetData(int[] data)
        {
            this.data = data;
        }
        public double PolinomGorner()
        {
            float x = 1.5f;
            int n = data.Length - 1;
            float y = data[n];

            for (int i = n - 1; i >= 0; i--)
            {
                y = x * y + data[i];
            }
            return y;
        }
        public double Gorner(int i = 0)
        {
            double x = 1.5;
            if (i >= data.Length)
                return 0;
            return data[i] + x * Gorner(i + 1);
        }
        public void Run()
        {
            //Gorner();
            PolinomGorner();
        }
    }
}
