
using MysteryDetective.Core.Algorithms;
using MysteryDetective.Core.DataStructures;
using System;
using System.Collections.Generic;

namespace MysteryDetective.Bench
{
    class Program
    {
        static void Main(string[] args)
        {
            Graph mansion = new Graph();

            // Add mansion connections
            mansion.AddEdge("R01", "R02", 2);
            mansion.AddEdge("R01", "R03", 3);
            mansion.AddEdge("R02", "R04", 3);
            mansion.AddEdge("R02", "R05", 2);
            mansion.AddEdge("R03", "R05", 2);
            mansion.AddEdge("R04", "R06", 2);
            mansion.AddEdge("R05", "R06", 3);
            mansion.AddEdge("R06", "R07", 2);
            mansion.AddEdge("R07", "R08", 3);

            Console.WriteLine("MYSTERY DETECTIVE GAME");
            Console.WriteLine("----------------------");

            Console.WriteLine("Total Rooms: " +
                mansion.GetVertexCount());

            Console.WriteLine();

            Console.WriteLine("All Mansion Rooms:");

            foreach (string room in mansion.GetVertices())
            {
                Console.WriteLine(room);
            }

            Console.WriteLine();

            Console.WriteLine("Neighbours of R01:");

            foreach (Graph.Edge edge in mansion.GetNeighbours("R01"))
            {
                Console.WriteLine(
                    edge.Destination +
                    " - Travel Time: " +
                    edge.TravelTime);
            }

            Console.WriteLine();

            Console.WriteLine("Does R06 exist? " +
                mansion.ContainsVertex("R06"));

            Console.WriteLine("Does R10 exist? " +
                mansion.ContainsVertex("R10"));

            BFS bfs = new BFS();

            List<string> result = bfs.Traverse(mansion, "R01");

            Console.WriteLine();
            Console.WriteLine("BFS Exploration Order:");

            foreach (string room in result)
            {
                Console.WriteLine(room);
            }

            // STEP 8: DFS ALGORITHM
            DFS dfs = new DFS();

            List<string> dfsResult =
                dfs.Traverse(mansion, "R01");

            Console.WriteLine();
            Console.WriteLine("DFS Exploration Order:");

            foreach (string room in dfsResult)
            {
                Console.WriteLine(room);
            }

            // STEP 9: DIJKSTRA ALGORITHM

            Dijkstra dijkstra = new Dijkstra();

            Dictionary<string, int> shortestDistances =
                dijkstra.FindShortestPaths(mansion, "R01");

            Console.WriteLine();
            Console.WriteLine("DIJKSTRA SHORTEST PATHS:");

            foreach (KeyValuePair<string, int> item in shortestDistances)
            {
                Console.WriteLine(
                    item.Key + " = " + item.Value);
            }

            Console.ReadKey();
        }
    }
}
