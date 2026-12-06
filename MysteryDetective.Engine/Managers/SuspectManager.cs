using System;
using System.Collections.Generic;
using MysteryDetective.Core.Models;

namespace MysteryDetective.Engine.Managers
{
    public class SuspectManager
    {
        private List<SuspectData> suspects;
        private HashSet<string> interrogatedSuspects;

        public SuspectManager(CaseData currentCase)
        {
            if (currentCase == null)
                throw new ArgumentNullException("currentCase");

            if (currentCase.Suspects == null)
                throw new InvalidOperationException("Suspect list is missing.");

            suspects = currentCase.Suspects;
            interrogatedSuspects = new HashSet<string>();
        }

        // Get all suspects
        public List<SuspectData> GetAllSuspects()
        {
            return new List<SuspectData>(suspects);
        }

        // Interrogate a suspect
        public SuspectData InterrogateSuspect(string suspectId)
        {
            if (string.IsNullOrWhiteSpace(suspectId))
                return null;

            foreach (SuspectData suspect in suspects)
            {
                if (suspect.Id == suspectId)
                {
                    if (interrogatedSuspects.Contains(suspectId))
                        return null;

                    interrogatedSuspects.Add(suspectId);

                    return suspect;
                }
            }

            return null;
        }

        // Check whether suspect was already interrogated
        public bool IsInterrogated(string suspectId)
        {
            return interrogatedSuspects.Contains(suspectId);
        }

        // Get total interrogated suspects
        public int GetInterrogatedCount()
        {
            return interrogatedSuspects.Count;
        }
    }
}
