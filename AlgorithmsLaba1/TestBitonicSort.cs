using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorithmsLaba1
{
    class TestBitonicSort
    {
        private int testDataSize;
        private int resultDataSize;
        private int[] array;
        IAlgorithms algorithm;
        public TestBitonicSort(IAlgorithms algorithm, int testDataSize, int resultDataSize)
        {
            array = GeneretePowerArray(testDataSize);
            this.testDataSize = testDataSize;
            this.resultDataSize = resultDataSize;
            this.algorithm = algorithm;
        }
        public (double[],int[]) RunTest()
        {
            Test test = new Test();
            double[] result = new double[resultDataSize];
            int[] data = new int[resultDataSize];
            for (int i = 0; i < resultDataSize; i++)
            {
                data[i] = i + 1;
                if (algorithm is BitonicSort bitonicSort)
                {
                    bitonicSort.GetData(GivePartOfPowerArray(data[i], array));
                }
                result[i] = test.Run(algorithm);
            }
            return (result, data);
        }
        public int[] GeneretePowerArray(int size)
        {
            Random random = new Random();
            int[] data = new int[(long)Math.Pow(2, size)];
            for (int i = 0; i < data.Length; i++)
            {
                data[i] = random.Next(1, int.MaxValue);
            }
            return data;
        }
        public int[] GivePartOfPowerArray(int size, int[] data)
        {
            int[] testData = new int[(long)Math.Pow(2, size)];
            for (int i = 0; i < testData.Length; i++)
            {
                testData[i] = data[i];
            }
            return testData;
        }
    }
}
