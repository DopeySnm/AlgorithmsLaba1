using AlgorithmsLaba1.Algorithms;
using AlgorithmsLaba1.Algorithms.DataStructures.Graph;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace AlgorithmsLaba1
{
    class Program
    {
        static void Main(string[] args)
        {
            MainMenu();
        }
        static void MainMenu()
        {
            do
            {
                string[] options = new string[] { "Меню теста алгоритмов на основе массива", "KraskalsAlgorithm", "BitonicSort", "MatrixMulTest", "ExponentiationTest" };
                string topContents = $"Меню тестов(бета)";
                string downContent = "Enter войти | Esc выйти";
                MenuRendering menu = new MenuRendering(options, topContents, downContent);
                int indexOptions = 0;
                int selectedIndex = menu.Run(ref indexOptions);
                double[] result;
                int[] dataSize;
                int inputSize;
                int inputPoint;
                switch (selectedIndex)
                {
                    case -2:
                        Environment.Exit(0);
                        break;
                    case 0:
                        ArrayAlgMenu();
                        break;
                    case 1:
                        Console.Clear();
                        KraskalsAlgorithm kraskalsAlgorithm = new KraskalsAlgorithm();
                        Console.WriteLine("Введите максимальный размер данных");
                        inputSize = int.Parse(Console.ReadLine());
                        Console.WriteLine("Введите количество точек");
                        inputPoint = int.Parse(Console.ReadLine());
                        TestGraphAlgorithm testGraphAlgorithm = new TestGraphAlgorithm(kraskalsAlgorithm, inputSize, inputPoint);
                        (result, dataSize) = testGraphAlgorithm.RunTest();
                        WriteResult(result, dataSize, "KraskalsAlgorithm");
                        break;
                    case 2:
                        Console.Clear();
                        BitonicSort bitonicSort = new BitonicSort();
                        Console.WriteLine("Введите максимальный размер данных");
                        inputSize = int.Parse(Console.ReadLine());
                        Console.WriteLine("Введите количество точек");
                        inputPoint = int.Parse(Console.ReadLine());
                        TestBitonicSort bitonicSortTest = new TestBitonicSort(bitonicSort, inputSize, inputPoint);
                        (result, dataSize) = bitonicSortTest.RunTest();
                        WriteResult(result, dataSize, "BitonicSort");
                        break;
                    case 3:
                        Console.Clear();
                        MatrixMul matrixMul = new MatrixMul();
                        int x = int.Parse(Console.ReadLine());
                        int y = int.Parse(Console.ReadLine());
                        int resX = int.Parse(Console.ReadLine());
                        int resY = int.Parse(Console.ReadLine());
                        TestMatrixMul testMatrixMul = new TestMatrixMul(matrixMul, x, y, resX, resY);
                        var (a, b) = testMatrixMul.RunTest();
                        WriteResult(a, b, "MatrixMul");
                        break;
                    case 4:
                        Console.Clear();
                        Exponentiation exponentiation = new Exponentiation();
                        Console.WriteLine("Введите число");
                        int num = int.Parse(Console.ReadLine());
                        Console.WriteLine("Введите степень");
                        int pow = int.Parse(Console.ReadLine());
                        TestExponentiationAlgorithm testExponentiation = new TestExponentiationAlgorithm(exponentiation, num, pow);
                        Dictionary<string, double[]> temp;
                        (temp, dataSize) = testExponentiation.RunTest();
                        foreach (var item in temp)
                        {
                            WriteResult(item.Value, dataSize, item.Key);
                        }
                        break;
                }
            } while (true);
        }
        static void GivArrayAlgorithm(int count)
        {
            IAlgorithms[] algorithms = new IAlgorithms[9];
            algorithms[0] = new ConstantAlgorithm();
            algorithms[1] = new SumElement();
            algorithms[2] = new MulEleents();
            algorithms[3] = new BubbleSort();
            algorithms[4] = new Quicksort();
            algorithms[5] = new CombSort();
            algorithms[6] = new TimSort();
            algorithms[7] = new DirectAlgorithm();
            algorithms[8] = new GornerAlgorithm();
            TestArrayAlgorithms test = new TestArrayAlgorithms();

            Console.WriteLine($"Алгоритм: { algorithms[count].ToString().Split(".")[1]}");
            Console.WriteLine("Введите общее тестируемых данных колличество данных");
            int sizeArr = int.Parse(Console.ReadLine());
            Console.WriteLine("Введите колличество точек");
            int pointArr = int.Parse(Console.ReadLine());
            double[] result;
            int[] dataSize;
            (result, dataSize) = test.TestRun(algorithms[count], sizeArr, pointArr);
            WriteResult(result, dataSize, $"{algorithms[count].ToString().Split(".")[1]}");
        }
        static void ArrayAlgMenu()
        {
            do
            {
                string[] options = new string[] { "ConstantAlgorithm", "SumElement", "MulEleents", "BubbleSort", "Quicksort", "CombSort", "TimSort", "DirectAlgorithm", "GornerAlgorithm" };
                string topContents = $"Мееню массивных алгоритмов";
                string downContent = "Enter войти | Esc назад";
                MenuRendering menu = new MenuRendering(options, topContents, downContent);
                int indexOptions = 0;
                int selectedIndex = menu.Run(ref indexOptions);
                if (selectedIndex == -2)
                {
                    MainMenu();
                }
                else
                {
                    Console.Clear();
                    GivArrayAlgorithm(selectedIndex);
                }
            } while (true);
        }
        static void WriteResult(double[,] result, int[][] data, string nameCsv)
        {
            StringBuilder stringBuilder = new StringBuilder();
            string[] path = new string[result.Length + 1];
            for (int i = -1; i < result.GetLength(0); i++)
            {
                if (i == -1)
                {
                    for (int j = 0; j < result.GetLength(1); j++)
                    {
                        if (j == 0)
                        {
                            stringBuilder.Append($"0_{data[0][j]}_");
                        }
                        else
                        {
                            stringBuilder.Append($"{data[0][j]}_");
                        }
                    }
                }
                else
                {
                    for (int j = 0; j < result.GetLength(1); j++)
                    {
                        if (j == 0)
                        {
                            stringBuilder.Append($"{data[1][i]}_{result[i, j]}_");
                        }
                        else
                        {
                            stringBuilder.Append($"{result[i, j]}_");
                        }
                    }
                }
                path[i + 1] = stringBuilder.ToString();
                stringBuilder.Clear();
            }
            File.WriteAllLines($"..//..//..//..//{nameCsv}.csv", path);
        }
        static void WriteResult(double[] result, int[] data, string nameCsv)
        {
            string[] path = new string[result.Length];
            for (int i = 0; i < result.Length; i++)
            {
                path[i] = $"{data[i]}_{result[i]}";
            }
            File.WriteAllLines($"..//..//..//..//{nameCsv}.csv", path);
        }
    }
}
