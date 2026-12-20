
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using MysteryDetective.Core.Models;
using MysteryDetective.Engine.Managers;

namespace MysteryDetective.Tests
{
    [TestClass]
    public class SuspectManagerTests
    {
        private SuspectManager CreateManager()
        {
            CaseData testCase = new CaseData();

            testCase.CaseId = "CASE001";
            testCase.Title = "Mystery Case";
            testCase.Description = "Test investigation";

            testCase.Suspects = new List<SuspectData>();

            testCase.Suspects.Add(new SuspectData
            {
                Id = "S01",
                Name = "Mr. Butler",
                Description = "The mansion butler."
            });

            testCase.Suspects.Add(new SuspectData
            {
                Id = "S02",
                Name = "Lady Victoria",
                Description = "A mansion guest."
            });

            return new SuspectManager(testCase);
        }

        [TestMethod]
        public void Manager_ShouldReturnAllSuspects()
        {
            SuspectManager manager = CreateManager();

            List<SuspectData> suspects = manager.GetAllSuspects();

            Assert.AreEqual(2, suspects.Count);
        }

        [TestMethod]
        public void Manager_ShouldInterrogateValidSuspect()
        {
            SuspectManager manager = CreateManager();

            SuspectData result = manager.InterrogateSuspect("S01");

            Assert.IsNotNull(result);
            Assert.AreEqual("Mr. Butler", result.Name);
        }

        [TestMethod]
        public void Manager_ShouldNotInterrogateSameSuspectTwice()
        {
            SuspectManager manager = CreateManager();

            manager.InterrogateSuspect("S01");

            SuspectData result = manager.InterrogateSuspect("S01");

            Assert.IsNull(result);
        }

        [TestMethod]
        public void Manager_ShouldRejectUnknownSuspect()
        {
            SuspectManager manager = CreateManager();

            SuspectData result = manager.InterrogateSuspect("S99");

            Assert.IsNull(result);
        }

        [TestMethod]
        public void Manager_ShouldCountInterrogatedSuspects()
        {
            SuspectManager manager = CreateManager();

            manager.InterrogateSuspect("S01");
            manager.InterrogateSuspect("S02");

            Assert.AreEqual(2, manager.GetInterrogatedCount());
        }
    }
}
