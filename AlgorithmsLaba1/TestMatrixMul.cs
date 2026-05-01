using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorithmsLaba1
{
    class TestMatrixMul
    {
        private int[,] matrixA;
        private int[,] matrixB;
        private int dataSizeColumns;
        private int dataSizeRows;
        private double[,] result;
        private int pointRows;
        private int pointColumns;
        private IAlgorithms algorithm;
        public TestMatrixMul(IAlgorithms algorithm, int dataSizeRows, int dataSizeColumns, int pointRows, int pointColumns)
        {
            this.algorithm = algorithm;
            matrixA = GenereteMatrix(dataSizeRows, dataSizeColumns);
            matrixB = GenereteMatrix(dataSizeRows, dataSizeColumns);
            this.pointRows = pointRows;
            this.pointColumns = pointColumns;
            this.dataSizeColumns = dataSizeColumns;
            this.dataSizeRows = dataSizeRows;
            result = new double[pointRows, pointColumns];
        }
        public (double[,], int[][]) RunTest()
        {
            Test test = new Test();
            int stepRows = dataSizeRows / pointRows;
            int stepColumns = dataSizeColumns / pointColumns;
            int[][] dataSize = new int[2][];
            dataSize[0] = new int[pointColumns];
            dataSize[1] = new int[pointRows];
            int x = 0;
            for (int i = 0; i < dataSizeRows; i += stepRows)
            {
                int y = 0;
                for (int j = 0; j < dataSizeColumns; j += stepColumns)
                {
                    if (algorithm is MatrixMul matrixMul)
                    {
                        matrixMul.GetData(
                        GivePartOfTheMatrix(i + stepRows, j + stepColumns, matrixA),
                        GivePartOfTheMatrix(j + stepColumns, i + stepRows, matrixB));
                    }
                    result[x, y] = test.Run(algorithm);
                    dataSize[0][y] = j + stepColumns;
                    y++;
                }
                dataSize[1][x] = i + stepRows;
                x++;
            }
            return (result, dataSize);
        }
        public int[,] GivePartOfTheMatrix(int rows, int columns, int[,] matrix)
        {
            int[,] testData = new int[rows, columns];
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    testData[i, j] = matrix[i, j];
                }
            }
            return testData;
        }
        public int[,] GenereteMatrix(int rows, int columns)
        {
            Random random = new Random();
            int[,] matrix = new int[rows, columns];
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    matrix[i, j] = random.Next(1, int.MaxValue);
                }
            }
            return matrix;
        }
    }
}
