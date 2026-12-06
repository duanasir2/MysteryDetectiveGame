using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using MysteryDetective.Core.Models;
using MysteryDetective.Core.DataStructures;

namespace MysteryDetective.Core.Services
{
    public class CaseLoader
    {
        public CaseData LoadCase(string filePath, Graph mansionGraph)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException(
                    "Case JSON file was not found."
                );

            string json = File.ReadAllText(filePath);

            CaseData caseData =
                JsonConvert.DeserializeObject<CaseData>(json);

            if (caseData == null)
                throw new InvalidOperationException(
                    "Invalid case data."
                );

            if (string.IsNullOrWhiteSpace(caseData.CaseId) ||
                string.IsNullOrWhiteSpace(caseData.Title) ||
                string.IsNullOrWhiteSpace(caseData.Description))
            {
                throw new InvalidOperationException(
                    "Case information is incomplete."
                );
            }

            if (caseData.Suspects == null ||
                caseData.Clues == null)
            {
                throw new InvalidOperationException(
                    "Suspects or clues information is missing."
                );
            }

            HashSet<string> suspectIds = new HashSet<string>();

            foreach (SuspectData suspect in caseData.Suspects)
            {
                if (suspect == null ||
                    string.IsNullOrWhiteSpace(suspect.Id) ||
                    string.IsNullOrWhiteSpace(suspect.Name) ||
                    string.IsNullOrWhiteSpace(suspect.Description))
                {
                    throw new InvalidOperationException(
                        "Suspect information is incomplete."
                    );
                }

                if (!suspectIds.Add(suspect.Id))
                    throw new InvalidOperationException(
                        "Duplicate suspect ID: " + suspect.Id
                    );
            }

            HashSet<string> clueIds = new HashSet<string>();

            foreach (ClueData clue in caseData.Clues)
            {
                if (clue == null ||
                    string.IsNullOrWhiteSpace(clue.Id) ||
                    string.IsNullOrWhiteSpace(clue.Name) ||
                    string.IsNullOrWhiteSpace(clue.Description) ||
                    string.IsNullOrWhiteSpace(clue.FoundAt))
                {
                    throw new InvalidOperationException(
                        "Clue information is incomplete."
                    );
                }

                if (!clueIds.Add(clue.Id))
                    throw new InvalidOperationException(
                        "Duplicate clue ID: " + clue.Id
                    );

                if (mansionGraph == null ||
                    !mansionGraph.ContainsVertex(clue.FoundAt))
                {
                    throw new InvalidOperationException(
                        "Clue room does not exist: " + clue.FoundAt
                    );
                }
            }

            return caseData;
        }
    }
}
