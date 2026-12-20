using System;
using MysteryDetective.Core.DataStructures;
using MysteryDetective.Core.Models;

namespace MysteryDetective.Engine.Managers
{
    public class GameSession
    {
        public PlayerState Player { get; private set; }
        public CaseData CurrentCase { get; private set; }
        public Graph MansionGraph { get; private set; }

        public ClueManager Clues { get; private set; }
        public InvestigationManager Investigation { get; private set; }
        public CaseProgressionManager Progression { get; private set; }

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

            movementHistory = new MyStack();

            Clues = new ClueManager(currentCase);

            Investigation = new InvestigationManager(
                currentCase, Clues
            );

            Progression = new CaseProgressionManager(
                Investigation
            );
        }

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

        public bool UndoMove()
        {
            if (movementHistory.IsEmpty())
                return false;

            string previousRoom = movementHistory.Pop();

            Player.MoveTo(previousRoom);

            return true;
        }
        public bool InterrogateSuspect(string suspectId)
        {
            var suspect = Investigation.Suspects.InterrogateSuspect(suspectId);

            if (suspect == null)
                return false;

            Progression.CheckProgress();

            return true;
        }

        public bool CollectClue(string clueId)
        {
            bool result = Clues.CollectClue(
                clueId,
                Player.CurrentRoomId
            );

            if (result)
            {
                Player.CollectClue();
                Progression.CheckProgress();
            }

            return result;
        }
    }
}
