
using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using MysteryDetective.Core.Models;
using MysteryDetective.Core.DataStructures;

namespace MysteryDetective.Core.Services
{
    public class MansionLoader
    {
        public Graph LoadGraph(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException(
                    "Mansion JSON file was not found."
                );

            string json = File.ReadAllText(filePath);

            MansionData mansion =
                JsonConvert.DeserializeObject<MansionData>(json);

            if (mansion == null || mansion.Rooms == null)
                throw new InvalidOperationException(
                    "Invalid mansion data."
                );

            Graph graph = new Graph();

            HashSet<string> roomIds = new HashSet<string>();

            // STEP 1: Validate and add rooms
            foreach (RoomData room in mansion.Rooms)
            {
                if (room == null ||
                    string.IsNullOrWhiteSpace(room.Id) ||
                    string.IsNullOrWhiteSpace(room.Name))
                {
                    throw new InvalidOperationException(
                        "Room information is incomplete."
                    );
                }

                if (!roomIds.Add(room.Id))
                    throw new InvalidOperationException(
                        "Duplicate room ID: " + room.Id
                    );

                graph.AddVertex(room.Id);
            }

            // STEP 2: Add doors as graph edges
            HashSet<string> addedEdges = new HashSet<string>();

            foreach (RoomData room in mansion.Rooms)
            {
                if (room.Doors == null)
                    continue;

                foreach (DoorData door in room.Doors)
                {
                    if (door == null ||
                        string.IsNullOrWhiteSpace(door.DestinationRoomId))
                    {
                        throw new InvalidOperationException(
                            "Invalid door information."
                        );
                    }

                    if (!roomIds.Contains(door.DestinationRoomId))
                        throw new InvalidOperationException(
                            "Destination room does not exist: " +
                            door.DestinationRoomId
                        );

                    if (door.TravelTime <= 0)
                        throw new InvalidOperationException(
                            "Travel time must be positive."
                        );

                    string first = room.Id;
                    string second = door.DestinationRoomId;

                    if (string.CompareOrdinal(first, second) > 0)
                    {
                        string temp = first;
                        first = second;
                        second = temp;
                    }

                    string edgeKey = first + "|" + second;

                    if (addedEdges.Contains(edgeKey))
                        continue;

                    graph.AddEdge(
                        room.Id,
                        door.DestinationRoomId,
                        door.TravelTime
                    );

                    addedEdges.Add(edgeKey);
                }
            }

            return graph;
        }
    }
}
