using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using MysteryDetective.Core.Models;
using MysteryDetective.Engine.Managers;

namespace MysteryDetective.Tests
{
    [TestClass]
    public class CaseProgressionTests
    {
        private InvestigationManager CreateInvestigation()
        {
            CaseData testCase = new CaseData();

            testCase.CaseId = "CASE001";
            testCase.Title = "Diamond Mystery";
            testCase.Description = "Test investigation";

            testCase.Suspects = new List<SuspectData>();

            testCase.Suspects.Add(new SuspectData
            {
                Id = "S01",
                Name = "Mr. Butler",
                Description = "The butler"
            });

            testCase.Suspects.Add(new SuspectData
            {
                Id = "S02",
                Name = "Lady Victoria",
                Description = "A guest"
            });

            testCase.Clues = new List<ClueData>();

            testCase.Clues.Add(new ClueData
            {
                Id = "C01",
                Name = "Broken Glass",
                Description = "Glass near entrance",
                FoundAt = "R01"
            });

            return new InvestigationManager(testCase);
        }

        [TestMethod]
        public void Investigation_ShouldStartIncomplete()
        {
            InvestigationManager investigation =
                CreateInvestigation();

            Assert.IsFalse(
                investigation.IsInvestigationComplete()
            );
        }

        [TestMethod]
        public void Investigation_ShouldCompleteAfterAllTasks()
        {
            InvestigationManager investigation =
                CreateInvestigation();

            investigation.Suspects.InterrogateSuspect("S01");
            investigation.Suspects.InterrogateSuspect("S02");

            investigation.Clues.CollectClue("C01", "R01");

            Assert.IsTrue(
                investigation.IsInvestigationComplete()
            );
        }

        [TestMethod]
        public void Case_ShouldRemainIncompleteIfClueIsMissing()
        {
            InvestigationManager investigation =
                CreateInvestigation();

            investigation.Suspects.InterrogateSuspect("S01");
            investigation.Suspects.InterrogateSuspect("S02");

            Assert.IsFalse(
                investigation.IsInvestigationComplete()
            );
        }

        [TestMethod]
        public void CaseProgression_ShouldCompleteCase()
        {
            InvestigationManager investigation =
                CreateInvestigation();

            CaseProgressionManager progression =
                new CaseProgressionManager(investigation);

            investigation.Suspects.InterrogateSuspect("S01");
            investigation.Suspects.InterrogateSuspect("S02");

            investigation.Clues.CollectClue("C01", "R01");

            bool result = progression.CheckProgress();

            Assert.IsTrue(result);
            Assert.IsTrue(progression.IsCaseCompleted);
        }

        [TestMethod]
        public void CaseProgression_ShouldRemainIncomplete()
        {
            InvestigationManager investigation =
                CreateInvestigation();

            CaseProgressionManager progression =
                new CaseProgressionManager(investigation);

            bool result = progression.CheckProgress();

            Assert.IsFalse(result);
            Assert.IsFalse(progression.IsCaseCompleted);
        }
    }
}
