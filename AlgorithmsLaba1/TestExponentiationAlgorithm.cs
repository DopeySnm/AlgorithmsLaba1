using AlgorithmsLaba1.Algorithms;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorithmsLaba1
{
    class TestExponentiationAlgorithm
    {
        private Exponentiation exponentiation;
        private int num;
        private int maxPow;
        private double[] resultSimple;
        private double[] resultRecursive;
        private double[] resultQuick;
        private double[] resultClassicQuick;
        public TestExponentiationAlgorithm(Exponentiation exponentiation, int num, int maxPow)
        {
            this.exponentiation = exponentiation;
            this.num = num;
            this.maxPow = maxPow;
            resultSimple = new double[maxPow];
            resultRecursive = new double[maxPow];
            resultQuick = new double[maxPow];
            resultClassicQuick = new double[maxPow];
        }
        public (Dictionary<string, double[]>, int[]) RunTest()
        {
            Dictionary<string, double[]> result = new Dictionary<string, double[]>();
            int x = 0;
            int[] data = new int[maxPow];
            for (int i = 1; i < maxPow; i++)
            {
                data[i] = i;
                int temp;
                resultSimple[i] = exponentiation.SimplePow(num, i)[1];
                (temp, resultRecursive[i]) = exponentiation.RecursivePow(num, i);
                resultQuick[i] = exponentiation.QuickPow(num, i)[1];
                resultClassicQuick[i] = exponentiation.ClassicQuickPow(num, i)[1];
            }
            result.Add("SimplePow", resultSimple);
            result.Add("RecursivePow", resultRecursive);
            result.Add("QuickPow", resultQuick);
            result.Add("ClassicQuickPow", resultClassicQuick);
            return (result, data);
        }
    }
}
