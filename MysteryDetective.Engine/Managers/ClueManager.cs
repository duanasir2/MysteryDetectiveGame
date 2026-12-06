using System;
using System.Collections.Generic;
using MysteryDetective.Core.Models;

namespace MysteryDetective.Engine.Managers
{
    public class ClueManager
    {
        private List<ClueData> clues;
        private HashSet<string> collectedClueIds;

        public ClueManager(CaseData currentCase)
        {
            if (currentCase == null)
                throw new ArgumentNullException("currentCase");

            if (currentCase.Clues == null)
                throw new InvalidOperationException("Clue list is missing.");

            clues = currentCase.Clues;
            collectedClueIds = new HashSet<string>();
        }

        // Get all clues
        public List<ClueData> GetAllClues()
        {
            return new List<ClueData>(clues);
        }

        // Get clues available in a particular room
        public List<ClueData> GetCluesInRoom(string roomId)
        {
            List<ClueData> roomClues = new List<ClueData>();

            if (string.IsNullOrWhiteSpace(roomId))
                return roomClues;

            foreach (ClueData clue in clues)
            {
                if (clue.FoundAt == roomId &&
                    !collectedClueIds.Contains(clue.Id))
                {
                    roomClues.Add(clue);
                }
            }

            return roomClues;
        }

        // Collect a clue from the player's current room
        public bool CollectClue(string clueId, string currentRoomId)
        {
            if (string.IsNullOrWhiteSpace(clueId) ||
                string.IsNullOrWhiteSpace(currentRoomId))
                return false;

            foreach (ClueData clue in clues)
            {
                if (clue.Id == clueId)
                {
                    if (clue.FoundAt != currentRoomId)
                        return false;

                    if (collectedClueIds.Contains(clueId))
                        return false;

                    collectedClueIds.Add(clueId);

                    return true;
                }
            }

            return false;
        }

        // Check whether a clue is collected
        public bool IsCollected(string clueId)
        {
            return collectedClueIds.Contains(clueId);
        }

        // Get total collected clues
        public int GetCollectedCount()
        {
            return collectedClueIds.Count;
        }
    }
}
