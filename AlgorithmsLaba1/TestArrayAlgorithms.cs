using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorithmsLaba1
{
    class TestArrayAlgorithms
    {
        private int testDataSize;
        private int resultDataSize;
        private int[] array;
        public TestArrayAlgorithms()
        {

        }
        public (double[], int[]) TestRun(IAlgorithms algorithm, int testDataSize, int resultDataSize)
        {
            Test test = new Test();
            array = GenereteArrayData(testDataSize);
            this.testDataSize = testDataSize;
            this.resultDataSize = resultDataSize;
            double[] result = new double[resultDataSize];
            int[] data = new int[resultDataSize];
            for (int i = 0; i < resultDataSize; i++)
            {
                data[i] = (i + 1) * (testDataSize / resultDataSize);
                if (algorithm is ArrayAlgorithms arrayAlgo)
                {
                    arrayAlgo.GetData(GivePartOfTheArray(data[i], array));
                }
                result[i] = test.Run(algorithm);
            }
            return (result, data);
        }
        public int[] GenereteArrayData(int size)
        {
            Random random = new Random();
            int[] data = new int[size];
            for (int i = 0; i < data.Length; i++)
            {
                data[i] = random.Next(1, int.MaxValue);
            }
            return data;
        }
        public int[] GivePartOfTheArray(int size, int[] data)
        {
            int[] testData = new int[size];
            for (int j = 0; j < testData.Length; j++)
            {
                testData[j] = data[j];
            }
            return testData;
        }
    }
}
