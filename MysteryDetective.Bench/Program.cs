using System.IO;
using MysteryDetective.Core.Services;
using MysteryDetective.Core.Algorithms;
using MysteryDetective.Core.DataStructures;
using MysteryDetective.Core.Models;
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

            // STEP 10: MAX HEAP TESTING

            MaxHeap suspicionHeap = new MaxHeap();

            suspicionHeap.Insert(45);
            suspicionHeap.Insert(80);
            suspicionHeap.Insert(30);
            suspicionHeap.Insert(95);
            suspicionHeap.Insert(60);

            Console.WriteLine();
            Console.WriteLine("MAX HEAP - SUSPECT RANKING");

            Console.WriteLine("Highest Suspicion Score: "
                + suspicionHeap.GetMax());

            Console.WriteLine();
            Console.WriteLine("Scores in Descending Order:");

            while (suspicionHeap.Count > 0)
            {
                Console.WriteLine(suspicionHeap.ExtractMax());
            }

            // STEP 11: TRIE TESTING

            Trie clueTrie = new Trie();

            // Add clues
            clueTrie.Insert("Broken Glass");
            clueTrie.Insert("Burnt Letter");
            clueTrie.Insert("Blood Stain");
            clueTrie.Insert("Secret Key");
            clueTrie.Insert("Silver Ring");

            // Search clues using prefix
            List<string> searchResults =
                clueTrie.SearchByPrefix("Br");

            Console.WriteLine();
            Console.WriteLine("TRIE - CLUE SEARCH");

            Console.WriteLine("Searching for prefix: Br");

            Console.WriteLine("Matching Clues:");

            foreach (string clue in searchResults)
            {
                Console.WriteLine(clue);
            }

            // STEP 12: STACK TESTING

            MyStack actionHistory = new MyStack();

            // Add detective actions
            actionHistory.Push("Entered Library");
            actionHistory.Push("Opened Drawer");
            actionHistory.Push("Collected Key");

            Console.WriteLine();
            Console.WriteLine("STACK - ACTION HISTORY");

            Console.WriteLine("Latest Action: " +
                actionHistory.Peek());

            Console.WriteLine("Undo Action: " +
                actionHistory.Pop());

            Console.WriteLine("Remaining Actions: " +
                actionHistory.Count);

            // STEP 13: QUEUE TESTING

            MyQueue interactionQueue = new MyQueue();

            // Add interactions
            interactionQueue.Enqueue("Talk to Butler");
            interactionQueue.Enqueue("Inspect Library");
            interactionQueue.Enqueue("Collect Evidence");

            Console.WriteLine();
            Console.WriteLine("QUEUE - INTERACTION SYSTEM");

            Console.WriteLine("Next Interaction: " +
                interactionQueue.Peek());

            Console.WriteLine("Processing: " +
                interactionQueue.Dequeue());

            Console.WriteLine("Remaining Interactions: " +
                interactionQueue.Count);
            // STEP 14: INTERVAL CHECKER TESTING

            IntervalChecker checker = new IntervalChecker();

            bool result1 = checker.HasOverlap(
                "10:00", "11:00",
                "10:30", "11:30"
            );

            bool result2 = checker.HasOverlap(
                "10:00", "11:00",
                "11:00", "12:00"
            );

            Console.WriteLine();
            Console.WriteLine("INTERVAL CHECKER - SCHEDULE TESTING");

            Console.WriteLine("First Schedule Overlap: " + result1);
            Console.WriteLine("Second Schedule Overlap: " + result2);

            // STEP 15: MANSION JSON LOADER TESTING

            string mansionPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "mansion.json"
            );

            MansionLoader mansionLoader = new MansionLoader();

            Graph loadedGraph = mansionLoader.LoadGraph(mansionPath);

            Console.WriteLine();
            Console.WriteLine("MANSION JSON LOADER TESTING");

            Console.WriteLine("Total Rooms: " +
                loadedGraph.GetVertexCount());

            int totalConnections = 0;

            List<string> loadedRooms = loadedGraph.GetVertices();

            foreach (string room in loadedRooms)
            {
                Console.WriteLine(
                    room + " Connections: " +
                    loadedGraph.GetNeighbours(room).Count
                );

                totalConnections +=
                    loadedGraph.GetNeighbours(room).Count;
            }

            Console.WriteLine(
                "Total Unique Connections: " +
                (totalConnections / 2)
            );

            // Test BFS using loaded graph
            BFS mansionBfs = new BFS();

            List<string> mansionTraversal =
                mansionBfs.Traverse(loadedGraph, "R01");

            Console.WriteLine();
            Console.WriteLine("MANSION BFS TRAVERSAL");

            foreach (string room in mansionTraversal)
            {
                Console.WriteLine(room);
            }

            // STEP 16: CASE JSON LOADER TESTING

            string casePath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "case.json"
            );

            CaseLoader caseLoader = new CaseLoader();

            CaseData loadedCase = caseLoader.LoadCase(
                casePath,
                loadedGraph
            );

            Console.WriteLine();
            Console.WriteLine("CASE JSON LOADER TESTING");

            Console.WriteLine("Case ID: " + loadedCase.CaseId);
            Console.WriteLine("Case Title: " + loadedCase.Title);

            Console.WriteLine();
            Console.WriteLine("TOTAL SUSPECTS: " +
                loadedCase.Suspects.Count);

            foreach (SuspectData suspect in loadedCase.Suspects)
            {
                Console.WriteLine(
                    suspect.Id + " - " + suspect.Name
                );
            }

            Console.WriteLine();
            Console.WriteLine("TOTAL CLUES: " +
                loadedCase.Clues.Count);

            foreach (ClueData clue in loadedCase.Clues)
            {
                Console.WriteLine(
                    clue.Id + " - " + clue.Name +
                    " | Room: " + clue.FoundAt
                );
            }

            Console.ReadKey();
        }
    }
}
