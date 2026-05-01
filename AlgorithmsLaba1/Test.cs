using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorithmsLaba1
{
    class Test
    {
        public double Run(IAlgorithms algorithm)
        {
            double[] srTime = new double[5];
            for (int j = 0; j < 5; j++)
            {
                Stopwatch time = new Stopwatch();
                time.Start();
                algorithm.Run();
                time.Stop();
                Math.Round(srTime[j] = time.Elapsed.TotalMilliseconds);
            }
            return AnamylCorrection(srTime);
        }
        private double AnamylCorrection(double[] time)
        {
            Array.Sort(time);
            return time[2];
        }
    }
}
