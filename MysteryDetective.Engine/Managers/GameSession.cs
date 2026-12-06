using MysteryDetective.Core.DataStructures;
using MysteryDetective.Core.Models;
using MysteryDetective.Engine.Managers;
using System;
using System.Collections.Generic;
namespace MysteryDetective.Engine.Managers
{
    public class GameSession
    {
        public PlayerState Player { get; private set; }
        public CaseData CurrentCase { get; private set; }
        public Graph MansionGraph { get; private set; }

        private MyStack movementHistory;
        private HashSet<string> collectedClueIds;

        public GameSession(
            CaseData currentCase,
            Graph mansionGraph,
            string startingRoomId)
        {
            if (currentCase == null)
                throw new ArgumentNullException("currentCase");

            if (mansionGraph == null)
                throw new ArgumentNullException("mansionGraph");

            if (!mansionGraph.ContainsVertex(startingRoomId))
                throw new ArgumentException("Starting room does not exist.");

            CurrentCase = currentCase;
            MansionGraph = mansionGraph;

            Player = new PlayerState(startingRoomId);

            movementHistory = new MyStack();
            collectedClueIds = new HashSet<string>();
        }

        // Move player to a connected room
        public bool MovePlayer(string destinationRoomId)
        {
            if (string.IsNullOrWhiteSpace(destinationRoomId))
                return false;

            if (!MansionGraph.ContainsVertex(destinationRoomId))
                return false;

            var neighbours = MansionGraph.GetNeighbours(
                Player.CurrentRoomId
            );

            bool isConnected = false;

            foreach (var edge in neighbours)
            {
                if (edge.Destination == destinationRoomId)
                {
                    isConnected = true;
                    break;
                }
            }

            if (!isConnected)
                return false;

            movementHistory.Push(Player.CurrentRoomId);

            Player.MoveTo(destinationRoomId);

            return true;
        }

        // Undo previous movement
        public bool UndoMove()
        {
            if (movementHistory.IsEmpty())
                return false;

            string previousRoom = movementHistory.Pop();

            Player.MoveTo(previousRoom);

            return true;
        }

        // Collect a clue from the current room
        public bool CollectClue(string clueId)
        {
            if (string.IsNullOrWhiteSpace(clueId))
                return false;

            foreach (var clue in CurrentCase.Clues)
            {
                if (clue.Id == clueId)
                {
                    if (clue.FoundAt != Player.CurrentRoomId)
                        return false;

                    if (collectedClueIds.Contains(clueId))
                        return false;

                    collectedClueIds.Add(clueId);

                    Player.CollectClue();

                    return true;
                }
            }

            return false;
        }
    }
}
