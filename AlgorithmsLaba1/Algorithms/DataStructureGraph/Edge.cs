using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorithmsLaba1.Algorithms.DataStructures.Graph
{
    class Edge
    {
        public int FromVertex { get; set; }
        public int ToVertex { get; set; }
        public int Weight { get; set; }
        public Edge(int from, int to, int weight = 1)
        {
            FromVertex = from;
            ToVertex = to;
            Weight = weight;
        }
        public override string ToString()
        {
            return $"({FromVertex}; {ToVertex})";
        }
    }
}
