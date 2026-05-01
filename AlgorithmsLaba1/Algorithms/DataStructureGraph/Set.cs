using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorithmsLaba1.Algorithms.DataStructures.Graph
{
    class Set
    {
        public Graph SetGraph;
        public List<int> Vertices;

        public Set(Edge edge)
        {
            SetGraph = new Graph(edge);

            Vertices = new List<int>();
            Vertices.Add(edge.FromVertex);
            Vertices.Add(edge.ToVertex);
        }

        public void Union(Set set, Edge connectingEdge)
        {
            SetGraph.Add(set.SetGraph);
            Vertices.AddRange(set.Vertices);
            SetGraph.Add(connectingEdge);
        }

        public void AddEdge(Edge edge)
        {
            SetGraph.Add(edge);
            Vertices.Add(edge.FromVertex);
            Vertices.Add(edge.ToVertex);
        }

        public bool Contains(int vertex)
        {
            return Vertices.Contains(vertex);
        }
    }
}
