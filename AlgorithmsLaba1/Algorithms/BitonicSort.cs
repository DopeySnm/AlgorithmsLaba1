using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorithmsLaba1
{
    class BitonicSort : ArrayAlgorithms, IAlgorithms
    {
        private int[] data;
        public BitonicSort(int[] arr)
        {
            data = arr;
        }
        public BitonicSort()
        {

        }
        public override void GetData(int[] data)
        {
            this.data = data;
        }
        public void Run()
        {
            BitonicSorting(lowIndex: 0, data.Length, true);
        }
        /// <summary>
        /// Меняет два эелемента между собой
        /// </summary>
        /// <param name="leftSide"> Левый элемент </param>
        /// <param name="rightSide"> Правый элемент </param>
        public void Swap(int leftSide,int rightSide)
        {
            int temporary = data[leftSide];
            data[leftSide] = data[rightSide];
            data[rightSide] = temporary;
        }

        /// <summary>
        /// Путем сравнивания двух элементов, определяет направление сортировки данного массива или подмассива
        /// </summary>
        /// <param name="data">Переданный массив или подмассив</param>
        /// <param name="i">Первый элемент для сравнения</param>
        /// <param name="j">Второй элемент для сравнения</param>
        /// <param name="directionOfSort">Направление сортировки (возрастание - true) (убывание - false)</param>
        public void CompareAndSwap(int i, int j, bool directionOfSort)
        {
            bool temporaryDirectionOfSort;

            temporaryDirectionOfSort = (data[i] > data[j]) ? true : false;

            if (directionOfSort == temporaryDirectionOfSort)
            {
                Swap(i, j);
            }

        }

        /// <summary>
        /// Рекурсивно создает битоническую последовательность первой половины исходного массива, затем вызывает метод BitonicMerge, 
        /// чтобы слить две половины массива и отсортировать в одном направлении
        /// </summary>
        /// <param name="data"></param>
        /// <param name="lowIndex">Стартовое значение для сортировки</param>
        /// <param name="arrLength">Количество элементов для сортировки</param>
        /// <param name="directionOfSort">Направление сортировки</param>
        public void BitonicSorting(int lowIndex, int arrLength, bool directionOfSort)
        {
            if (arrLength > 1)
            {
                int subArrLength = arrLength / 2;

                BitonicSorting(lowIndex, subArrLength, true);

                BitonicSorting(lowIndex + subArrLength, subArrLength, false);

                BitonicMerge(lowIndex, arrLength, directionOfSort);
            }
        }

        /// <summary>
        /// Рекурсивно сортирует переданную последовательность в указанном направлении
        /// </summary>
        /// <param name="data">Переданная последовательность</param>
        /// <param name="lowIndex">Стартовое значение для сортировки</param>
        /// <param name="arrLength">Количество элементов для сортировки</param>
        /// <param name="directionOfSort">Направление сортировки</param>
        public void BitonicMerge(int lowIndex, int arrLength, bool directionOfSort)
        {
            if (arrLength > 1)
            {
                int subArrLength = arrLength / 2;

                for (int i = lowIndex; i < lowIndex + subArrLength; i++)
                {
                    CompareAndSwap( i, i + subArrLength, directionOfSort);
                }

                BitonicMerge(lowIndex, subArrLength, directionOfSort);
                BitonicMerge(lowIndex + subArrLength, subArrLength, directionOfSort);

            }
        }

        //public void FinishSort(int[] arr, int arrLenght, bool isIncrease)
        //{
        //    BitonicSorting(arr, lowIndex: 0, arrLenght, isIncrease);
        //}
    }
}
