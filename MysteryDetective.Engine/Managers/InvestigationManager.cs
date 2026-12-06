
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
            return Suspects.GetInterrogatedCount() ==
                       GetTotalSuspects()
                   &&
                   Clues.GetCollectedCount() ==
                       GetTotalClues();
        }
    }
}
