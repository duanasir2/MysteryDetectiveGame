
using System;
using MysteryDetective.Core.Models;

namespace MysteryDetective.Engine.Managers
{
    public class InvestigationManager
    {
        public SuspectManager Suspects { get; private set; }
        public ClueManager Clues { get; private set; }

        public InvestigationManager(CaseData currentCase)
        {
            if (currentCase == null)
                throw new ArgumentNullException("currentCase");

            Suspects = new SuspectManager(currentCase);
            Clues = new ClueManager(currentCase);
        }

        public InvestigationManager(
            CaseData currentCase,
            ClueManager clueManager)
        {
            if (currentCase == null)
                throw new ArgumentNullException("currentCase");

            if (clueManager == null)
                throw new ArgumentNullException("clueManager");

            Suspects = new SuspectManager(currentCase);
            Clues = clueManager;
        }

        public InvestigationManager(GameSession gameSession)
        {
            if (gameSession == null)
                throw new ArgumentNullException("gameSession");

            Suspects = new SuspectManager(gameSession.CurrentCase);
            Clues = gameSession.Clues;
        }

        public int GetTotalSuspects()
        {
            return Suspects.GetAllSuspects().Count;
        }

        public int GetTotalClues()
        {
            return Clues.GetAllClues().Count;
        }

        public bool IsInvestigationComplete()
        {
            return Suspects.GetInterrogatedCount() == GetTotalSuspects()
                && Clues.GetCollectedCount() == GetTotalClues();
        }
    }
}
