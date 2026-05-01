using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorithmsLaba1
{
    class MatrixMul : IAlgorithms
    {
        private int[,] MatrixA;
        private int[,] MatrixB;
        private int[,] MartixResult;
        private int rowsA; // количество строк A
        private int columnsA; // количество столбцов A
        private int rowsB; // количество строк B
        private int columnsB; // количество столбцов B
        public MatrixMul(int[,] matrixA, int[,] matrixB)
        {   
            Check(matrixA, matrixB);
        }
        public MatrixMul()
        {

        }
        private void Check(int[,] matrixA, int[,] matrixB)
        {
            MatrixA = matrixA;
            MatrixB = matrixB;
            if (MatrixA != null && MatrixB != null)
            {
                rowsA = MatrixA.GetLength(0);
                columnsA = MatrixA.GetLength(1);
                rowsB = MatrixB.GetLength(0);
                columnsB = MatrixB.GetLength(1);
            }
            else
            {
                throw new Exception("Одна или обе матрицы были Null");
            }
        }
        public void GetData(int[,] matrixA, int[,] matrixB)
        {
            Check(matrixA, matrixB);
        }
        public void Run()
        {
            if (columnsA == rowsB)
            {
                MartixResult = new int[MatrixA.GetLength(0), MatrixB.GetLength(1)];
                int rowsResult = MartixResult.GetLength(0);
                int columnsResult = MartixResult.GetLength(1);
                for (int i = 0; i < rowsResult; i++)
                {
                    for (int j = 0; j < columnsResult; j++)
                    {
                        int temp = 0;
                        for (int k = 0; k < MatrixB.GetLength(0); k++)
                        {
                            temp += MatrixA[i, k] * MatrixB[k, j];
                        }
                        MartixResult[i, j] = temp;
                    }
                }
            }
            //else
            //{
            //    throw new Exception("Невозможно умножить матрицы, количество столбцов А не равнняется количеству строк матрицы B");
            //}
        }
    }
}
