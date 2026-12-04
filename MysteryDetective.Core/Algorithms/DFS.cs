
using System.Collections.Generic;
using MysteryDetective.Core.DataStructures;

namespace MysteryDetective.Core.Algorithms
{
    public class DFS
    {
        public List<string> Traverse(Graph graph, string startRoom)
        {
            List<string> visited = new List<string>();

            if (!graph.ContainsVertex(startRoom))
            {
                return visited;
            }

            Stack<string> stack = new Stack<string>();

            HashSet<string> discovered = new HashSet<string>();

            stack.Push(startRoom);
            discovered.Add(startRoom);

            while (stack.Count > 0)
            {
                string currentRoom = stack.Pop();

                visited.Add(currentRoom);

                List<Graph.Edge> neighbours =
                    graph.GetNeighbours(currentRoom);

                foreach (Graph.Edge edge in neighbours)
                {
                    if (!discovered.Contains(edge.Destination))
                    {
                        discovered.Add(edge.Destination);
                        stack.Push(edge.Destination);
                    }
                }
            }

            return visited;
        }
    }
}

