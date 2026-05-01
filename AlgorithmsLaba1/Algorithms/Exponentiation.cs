using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorithmsLaba1.Algorithms
{
    class Exponentiation
    {
        public int[] SimplePow(int num, int pow)
        {
            int res = 1;
            int f = 0;
            int operationsCount = 0;

            while (f < pow)
            {
                res *= num;
                f++;
                operationsCount += 3;
            }
            int[] arr = { res, operationsCount };
            return arr;
        }


        public (int, int) RecursivePow(int num, int pow)
        {
            if (pow == 0) return (1, 1);

            else if (pow % 2 == 0)
            {
                pow /= 2;
                (int, int) res = RecursivePow(num, pow);
                return (res.Item1 * res.Item1, res.Item2 + 5);
            }

            else
            {
                pow /= 2;
                (int, int) res = RecursivePow(num, pow);
                return (res.Item1 * res.Item1 * num, res.Item2 + 6);
            }
        }


        public int[] QuickPow(int num, int pow)
        {
            int operationsCount = 0;
            if (pow % 2 == 0)
            {
                int res = 1;

                while (pow != 0)
                {
                    pow /= 2;
                    num *= num;
                    if (pow % 2 == 1) res *= num;
                    operationsCount += 7;
                }
                int[] arr = { res, operationsCount };
                return arr;
            }
            else
            {
                int res = num;

                while (pow != 0)
                {
                    pow /= 2;
                    num *= num;
                    if (pow % 2 == 1) res *= num;
                    operationsCount += 8;
                }
                int[] arr = { res, operationsCount };
                return arr;
            }
        }

        public int[] ClassicQuickPow(int num, int pow)
        {
            int res = 1;
            int operationsCount = 0;

            while (pow != 0)
            {
                if (pow % 2 == 0)
                {
                    num *= num;
                    pow /= 2;
                    operationsCount += 5;
                }
                else
                {
                    res *= num;
                    pow--;
                    operationsCount += 3;
                }
            }
            int[] arr = { res, operationsCount };
            return arr;
        }
    }
}
