using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorithmsLaba1
{
    class Quicksort : ArrayAlgorithms, IAlgorithms
    {
        private int[] Data;
        public Quicksort(int[] data)
        {
            this.Data = data;
        }
        public Quicksort()
        {

        }
        public override void GetData(int[] data)
        {
            this.Data = data;
        }
        public void Run()
        {
            //Qsort(0, Data.Length - 1);
            sorting(0, Data.Length - 1);
        }
        public void sorting(long first, long last)
        {
            int p = Data[(last - first) / 2 + first];// ищем средний элемент
            int temp;
            long i = first, j = last;
            while (i <= j)
            {
                while (Data[i] < p && i <= last) ++i;
                while (Data[j] > p && j >= first) --j;
                if (i <= j)
                {
                    temp = Data[i];
                    Data[i] = Data[j];
                    Data[j] = temp;
                    ++i; --j;
                }
            }
            if (j > first) sorting(first, j);
            if (i < last) sorting(i, last);
        }
        //private void Qsort(int left, int right)
        //{
        //    if (left >= right)
        //    {
        //        return;
        //    }

        //    var pivot = Sorting(left, right);
        //    Qsort(left, pivot - 1);
        //    Qsort(pivot + 1, right);
        //}
        //private int Sorting(int left, int right)
        //{
        //    var pointer = left;

        //    for (int i = left; i <= right; i++)
        //    {
        //        if (Data[i].CompareTo(Data[right]).Equals(1))
        //        {
        //            Swop(pointer, i);
        //            pointer++;
        //        }
        //    }
        //    Swop(pointer, right);
        //    return pointer;
        //}
        //private void Swop(int positionA, int positionB)
        //{
        //    if (positionA < Data.Length && positionB < Data.Length)
        //    {
        //        var temp = Data[positionA];
        //        Data[positionA] = Data[positionB];
        //        Data[positionB] = temp;
        //    }
        //}
    }
}
