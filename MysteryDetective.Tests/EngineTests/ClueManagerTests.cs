using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using MysteryDetective.Core.Models;
using MysteryDetective.Engine.Managers;

namespace MysteryDetective.Tests
{
    [TestClass]
    public class ClueManagerTests
    {
        private ClueManager CreateManager()
        {
            CaseData testCase = new CaseData();

            testCase.CaseId = "CASE001";
            testCase.Title = "Diamond Mystery";
            testCase.Description = "Testing clues";

            testCase.Suspects = new List<SuspectData>();
            testCase.Clues = new List<ClueData>();

            testCase.Clues.Add(new ClueData
            {
                Id = "C01",
                Name = "Broken Glass",
                Description = "Broken glass near entrance",
                FoundAt = "R01"
            });

            testCase.Clues.Add(new ClueData
            {
                Id = "C02",
                Name = "Burnt Letter",
                Description = "A damaged letter",
                FoundAt = "R02"
            });

            testCase.Clues.Add(new ClueData
            {
                Id = "C03",
                Name = "Silver Key",
                Description = "A mysterious key",
                FoundAt = "R02"
            });

            return new ClueManager(testCase);
        }

        [TestMethod]
        public void Manager_ShouldReturnAllClues()
        {
            ClueManager manager = CreateManager();

            List<ClueData> clues = manager.GetAllClues();

            Assert.AreEqual(3, clues.Count);
        }

        [TestMethod]
        public void Manager_ShouldReturnCluesOfSpecificRoom()
        {
            ClueManager manager = CreateManager();

            List<ClueData> clues = manager.GetCluesInRoom("R02");

            Assert.AreEqual(2, clues.Count);
        }

        [TestMethod]
        public void Manager_ShouldCollectClueInCorrectRoom()
        {
            ClueManager manager = CreateManager();

            bool result = manager.CollectClue("C01", "R01");

            Assert.IsTrue(result);
            Assert.IsTrue(manager.IsCollected("C01"));
            Assert.AreEqual(1, manager.GetCollectedCount());
        }

        [TestMethod]
        public void Manager_ShouldNotCollectClueFromWrongRoom()
        {
            ClueManager manager = CreateManager();

            bool result = manager.CollectClue("C01", "R02");

            Assert.IsFalse(result);
            Assert.AreEqual(0, manager.GetCollectedCount());
        }

        [TestMethod]
        public void Manager_ShouldNotCollectSameClueTwice()
        {
            ClueManager manager = CreateManager();

            manager.CollectClue("C01", "R01");

            bool result = manager.CollectClue("C01", "R01");

            Assert.IsFalse(result);
            Assert.AreEqual(1, manager.GetCollectedCount());
        }
    }
}

