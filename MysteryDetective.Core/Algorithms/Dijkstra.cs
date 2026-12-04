
using System;
using System.Collections.Generic;
using MysteryDetective.Core.DataStructures;

namespace MysteryDetective.Core.Algorithms
{
    public class Dijkstra
    {
        public Dictionary<string, int> FindShortestPaths(
            Graph graph, string startRoom)
        {
            Dictionary<string, int> distances =
                new Dictionary<string, int>();

            HashSet<string> unvisited =
                new HashSet<string>();

            List<string> rooms = graph.GetVertices();

            foreach (string room in rooms)
            {
                distances.Add(room, int.MaxValue);
                unvisited.Add(room);
            }

            if (!graph.ContainsVertex(startRoom))
            {
                return distances;
            }

            distances[startRoom] = 0;

            while (unvisited.Count > 0)
            {
                string currentRoom = null;
                int smallestDistance = int.MaxValue;

                foreach (string room in unvisited)
                {
                    if (distances[room] < smallestDistance)
                    {
                        smallestDistance = distances[room];
                        currentRoom = room;
                    }
                }

                if (currentRoom == null)
                {
                    break;
                }

                unvisited.Remove(currentRoom);

                List<Graph.Edge> neighbours =
                    graph.GetNeighbours(currentRoom);

                foreach (Graph.Edge edge in neighbours)
                {
                    if (unvisited.Contains(edge.Destination))
                    {
                        int newDistance =
                            distances[currentRoom] + edge.TravelTime;

                        if (newDistance < distances[edge.Destination])
                        {
                            distances[edge.Destination] = newDistance;
                        }
                    }
                }
            }

            return distances;
        }
    }
}
