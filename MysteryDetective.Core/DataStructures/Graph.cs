
using System;
using System.Collections.Generic;

namespace MysteryDetective.Core.DataStructures
{
    public class Graph
    {
        // Connection between two rooms
        public class Edge
        {
            public string Destination { get; set; }
            public int TravelTime { get; set; }

            public Edge(string destination, int travelTime)
            {
                Destination = destination;
                TravelTime = travelTime;
            }
        }

        // Stores every room and its connected rooms
        private Dictionary<string, List<Edge>> adjacencyList;

        // Constructor
        public Graph()
        {
            adjacencyList = new Dictionary<string, List<Edge>>();
        }

        // Add a new room
        public void AddVertex(string roomId)
        {
            if (!adjacencyList.ContainsKey(roomId))
            {
                adjacencyList.Add(roomId, new List<Edge>());
            }
        }

        // Connect two rooms
        public void AddEdge(string room1, string room2, int travelTime)
        {
            if (travelTime <= 0)
            {
                throw new ArgumentException(
                    "Travel time must be positive."
                );
            }

            AddVertex(room1);
            AddVertex(room2);

            adjacencyList[room1].Add(
                new Edge(room2, travelTime)
            );

            adjacencyList[room2].Add(
                new Edge(room1, travelTime)
            );
        }

        // Get connected rooms
        public List<Edge> GetNeighbours(string roomId)
        {
            if (!adjacencyList.ContainsKey(roomId))
            {
                return new List<Edge>();
            }

            return new List<Edge>(adjacencyList[roomId]);
        }

        // Check whether a room exists
        public bool ContainsVertex(string roomId)
        {
            return adjacencyList.ContainsKey(roomId);
        }

        // Get total number of rooms
        public int GetVertexCount()
        {
            return adjacencyList.Count;
        }

        // Get all room IDs
        public List<string> GetVertices()
        {
            return new List<string>(adjacencyList.Keys);
        }
    }
}
