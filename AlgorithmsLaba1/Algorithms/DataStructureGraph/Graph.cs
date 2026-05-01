using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorithmsLaba1.Algorithms.DataStructures.Graph
{
    class Graph : IEnumerable<Edge>
    {
        private List<Edge> graph;
        public Graph()
        {
            graph = new List<Edge>();
        }
        public Graph(Edge val)
        {
            Edge[] value = new Edge[] { val };

            graph = new List<Edge>(value);
        }
        public void Add(Edge edge)
        {
            graph.Add(edge);
        }
        public void Add(Graph graph)
        {
            foreach (Edge edge in graph)
            {
                graph.Add(edge);
            }
        }
        public void Add(int[,] graph)
        {
            for (int i = 0; i < graph.GetLength(0); i++)
            {
                for (int j = i; j < graph.GetLength(1); j++)
                {
                    if (i != j)
                    {
                        this.graph.Add(new Edge(i, j, graph[i, j]));
                    }
                }
            }
        }
        public List<Edge> GetGraph()
        {
            return graph;
        }
        public IEnumerator<Edge> GetEnumerator()
        {
            return graph.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return graph.GetEnumerator();
        }
    }
}
