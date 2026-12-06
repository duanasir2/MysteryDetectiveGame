using Microsoft.VisualStudio.TestTools.UnitTesting;

using MysteryDetective.Core.DataStructures;
using MysteryDetective.Core.Models;
using MysteryDetective.Engine.Managers;

namespace MysteryDetective.Tests
{
    [TestClass]
    public class GameSessionTests
    {
        private GameSession CreateGame()
        {
            Graph graph = new Graph();

            graph.AddVertex("R01");
            graph.AddVertex("R02");
            graph.AddVertex("R03");

            graph.AddEdge("R01", "R02", 2);
            graph.AddEdge("R02", "R03", 3);

            CaseData testCase = new CaseData();

            testCase.CaseId = "CASE001";
            testCase.Title = "Test Case";
            testCase.Description = "Testing game session";

            testCase.Suspects = new System.Collections.Generic.List<SuspectData>();

            testCase.Clues = new System.Collections.Generic.List<ClueData>();

            testCase.Clues.Add(new ClueData
            {
                Id = "C01",
                Name = "Broken Glass",
                Description = "Glass found in the room",
                FoundAt = "R02"
            });

            return new GameSession(testCase, graph, "R01");
        }

        [TestMethod]
        public void Player_ShouldMoveToConnectedRoom()
        {
            GameSession game = CreateGame();

            bool result = game.MovePlayer("R02");

            Assert.IsTrue(result);
            Assert.AreEqual("R02", game.Player.CurrentRoomId);
        }

        [TestMethod]
        public void Player_ShouldNotMoveToDisconnectedRoom()
        {
            GameSession game = CreateGame();

            bool result = game.MovePlayer("R03");

            Assert.IsFalse(result);
            Assert.AreEqual("R01", game.Player.CurrentRoomId);
        }

        [TestMethod]
        public void Player_ShouldUndoMovement()
        {
            GameSession game = CreateGame();

            game.MovePlayer("R02");

            bool result = game.UndoMove();

            Assert.IsTrue(result);
            Assert.AreEqual("R01", game.Player.CurrentRoomId);
        }

        [TestMethod]
        public void Player_ShouldCollectClueInCorrectRoom()
        {
            GameSession game = CreateGame();

            game.MovePlayer("R02");

            bool result = game.CollectClue("C01");

            Assert.IsTrue(result);
            Assert.AreEqual(1, game.Player.CollectedClues);
        }

        [TestMethod]
        public void Player_ShouldNotCollectSameClueTwice()
        {
            GameSession game = CreateGame();

            game.MovePlayer("R02");

            game.CollectClue("C01");

            bool result = game.CollectClue("C01");

            Assert.IsFalse(result);
            Assert.AreEqual(1, game.Player.CollectedClues);
        }
    }
}
