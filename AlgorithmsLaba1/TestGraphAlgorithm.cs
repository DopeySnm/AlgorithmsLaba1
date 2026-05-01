using AlgorithmsLaba1.Algorithms;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorithmsLaba1
{
    class TestGraphAlgorithm
    {
        private int[,] graph;
        private int testDataSize;
        private int resultDataSize;
        private IAlgorithms algorithm;
        public TestGraphAlgorithm(IAlgorithms algorithm, int testDataSize, int resultDataSize)
        {
            graph = GenereteGraph(testDataSize);
            this.testDataSize = testDataSize;
            this.resultDataSize = resultDataSize;
            this.algorithm = algorithm;
        }
        public (double[], int[]) RunTest()
        {
            Test test = new Test();
            double[] result = new double[resultDataSize];
            int[] data = new int[resultDataSize]; 
            for (int i = 0; i < resultDataSize; i++)
            {
                if (i == 157 || i == 161 || i == 162)
                {
                    Console.WriteLine();
                }
                data[i] = (i + 1) * (testDataSize / resultDataSize);
                if (algorithm is KraskalsAlgorithm kraskalsAlgorithm)
                {
                    var temp = GivePartOfTheGraph(data[i], graph);
                    kraskalsAlgorithm.GetData(temp);
                }
                result[i] = test.Run(algorithm);
            }
            return (result, data);
        }
        public int[,] GenereteGraph(int size)
        {
            Random random = new Random();
            int[,] matrixGraph = new int[size, size];
            for (int i = 0; i < size; i++)
            {
                for (int j = i; j < size; j++)
                {
                    if (i != j)
                    {
                        matrixGraph[i, j] = random.Next(1, int.MaxValue);
                    }
                }
            }
            return matrixGraph;
        }
        public int[,] GivePartOfTheGraph(int size, int[,] graph)
        {
            int[,] matrixGraph = new int[size, size];
            for (int i = 0; i < size; i++)
            {
                for (int j = i; j < size; j++)
                {
                    if (i != j)
                    {
                        matrixGraph[i, j] = graph[i, j];
                    }
                }
            }
            return matrixGraph;
        }
    }
}
