using AlgorithmsLaba1.Algorithms.DataStructures.Graph;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorithmsLaba1.Algorithms
{
    class KraskalsAlgorithm : GraphArgorithms, IAlgorithms
    {
        private Graph graph;
        public override void GetData(int[,] graph)
        {
            this.graph = new Graph();
            this.graph.Add(graph);
        }
        public void Run()
        {
            var test = FindMinimumSpanningTree();
        }
        public Graph FindMinimumSpanningTree()
        {
            var disjointSets = new SystemOfDisjointSets();
            foreach (Edge edge in graph.GetGraph())
            {
                disjointSets.AddEdgeInSet(edge);
            }

            return disjointSets.Sets.First().SetGraph;
        }
    }
}
