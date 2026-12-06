using MysteryDetective.Core.DataStructures;
using MysteryDetective.Core.Models;
using System;

namespace MysteryDetective.Engine.Managers
{
    public class GameSession
    {
        public PlayerState Player { get; private set; }
        public CaseData CurrentCase { get; private set; }
        public Graph MansionGraph { get; private set; }
        public ClueManager Clues { get; private set; }

        private MyStack movementHistory;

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

            Clues = new ClueManager(currentCase);

            movementHistory = new MyStack();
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

        // Collect clue through ClueManager
        public bool CollectClue(string clueId)
        {
            bool result = Clues.CollectClue(
                clueId,
                Player.CurrentRoomId
            );

            if (result)
            {
                Player.CollectClue();
            }

            return result;
        }
    }
}
