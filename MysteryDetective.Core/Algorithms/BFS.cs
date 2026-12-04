
using System.Collections.Generic;
using MysteryDetective.Core.DataStructures;

namespace MysteryDetective.Core.Algorithms
{
    public class BFS
    {
        public List<string> Traverse(Graph graph, string startRoom)
        {
            List<string> visited = new List<string>();

            if (!graph.ContainsVertex(startRoom))
            {
                return visited;
            }

            Queue<string> queue = new Queue<string>();

            HashSet<string> discovered = new HashSet<string>();

            queue.Enqueue(startRoom);
            discovered.Add(startRoom);

            while (queue.Count > 0)
            {
                string currentRoom = queue.Dequeue();

                visited.Add(currentRoom);

                List<Graph.Edge> neighbours =
                    graph.GetNeighbours(currentRoom);

                foreach (Graph.Edge edge in neighbours)
                {
                    if (!discovered.Contains(edge.Destination))
                    {
                        discovered.Add(edge.Destination);
                        queue.Enqueue(edge.Destination);
                    }
                }
            }

            return visited;
        }
    }
}
