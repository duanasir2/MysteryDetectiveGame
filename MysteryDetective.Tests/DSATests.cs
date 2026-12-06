using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MysteryDetective.Core.Algorithms;
using MysteryDetective.Core.DataStructures;

namespace MysteryDetective.Tests
{
    [TestClass]
    public class DSATests
    {
        [TestMethod]
        public void Graph_ShouldAddVerticesAndEdges()
        {
            Graph graph = new Graph();

            graph.AddEdge("A", "B", 2);

            Assert.AreEqual(2, graph.GetVertexCount());
            Assert.IsTrue(graph.ContainsVertex("A"));
            Assert.AreEqual(1, graph.GetNeighbours("A").Count);
        }

        [TestMethod]
        public void BFS_ShouldVisitAllConnectedRooms()
        {
            Graph graph = new Graph();

            graph.AddEdge("A", "B", 2);
            graph.AddEdge("A", "C", 3);
            graph.AddEdge("B", "D", 2);

            BFS bfs = new BFS();
            List<string> result = bfs.Traverse(graph, "A");

            CollectionAssert.AreEqual(
                new List<string> { "A", "B", "C", "D" },
                result
            );
        }

        [TestMethod]
        public void DFS_ShouldVisitAllConnectedRooms()
        {
            Graph graph = new Graph();

            graph.AddEdge("A", "B", 2);
            graph.AddEdge("A", "C", 3);
            graph.AddEdge("B", "D", 2);

            DFS dfs = new DFS();
            List<string> result = dfs.Traverse(graph, "A");

            Assert.AreEqual(4, result.Count);
            Assert.IsTrue(result.Contains("A"));
            Assert.IsTrue(result.Contains("B"));
            Assert.IsTrue(result.Contains("C"));
            Assert.IsTrue(result.Contains("D"));
        }

        [TestMethod]
        public void Dijkstra_ShouldFindShortestDistance()
        {
            Graph graph = new Graph();

            graph.AddEdge("A", "B", 2);
            graph.AddEdge("A", "C", 5);
            graph.AddEdge("B", "C", 1);

            Dijkstra dijkstra = new Dijkstra();
            Dictionary<string, int> result =
                dijkstra.FindShortestPaths(graph, "A");

            Assert.AreEqual(0, result["A"]);
            Assert.AreEqual(2, result["B"]);
            Assert.AreEqual(3, result["C"]);
        }

        [TestMethod]
        public void MaxHeap_ShouldReturnLargestValue()
        {
            MaxHeap heap = new MaxHeap();

            heap.Insert(40);
            heap.Insert(90);
            heap.Insert(60);

            Assert.AreEqual(90, heap.GetMax());
            Assert.AreEqual(90, heap.ExtractMax());
            Assert.AreEqual(60, heap.GetMax());
        }


        [TestMethod]
        public void Trie_ShouldFindWordsByPrefix()
        {
            Trie trie = new Trie();

            trie.Insert("Broken Glass");
            trie.Insert("Burnt Letter");
            trie.Insert("Secret Key");

            List<string> result = trie.SearchByPrefix("B");

            Assert.AreEqual(2, result.Count);
            Assert.IsTrue(result.Contains("broken glass"));
            Assert.IsTrue(result.Contains("burnt letter"));
        }

        [TestMethod]
        public void Stack_ShouldFollowLIFO()
        {
            MyStack stack = new MyStack();

            stack.Push("Entered Room");
            stack.Push("Collected Key");

            Assert.AreEqual("Collected Key", stack.Pop());
            Assert.AreEqual(1, stack.Count);
        }

        [TestMethod]
        public void Queue_ShouldFollowFIFO()
        {
            MyQueue queue = new MyQueue();

            queue.Enqueue("Talk to Butler");
            queue.Enqueue("Inspect Library");

            Assert.AreEqual("Talk to Butler", queue.Dequeue());
            Assert.AreEqual(1, queue.Count);
        }

        [TestMethod]
        public void IntervalChecker_ShouldDetectOverlap()
        {
            IntervalChecker checker = new IntervalChecker();

            bool result = checker.HasOverlap(
                "10:00", "11:00",
                "10:30", "11:30"
            );

            Assert.IsTrue(result);
        }
    }
}
