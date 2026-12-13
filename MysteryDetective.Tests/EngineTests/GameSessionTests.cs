using Microsoft.VisualStudio.TestTools.UnitTesting;
using MysteryDetective.Core.DataStructures;
using MysteryDetective.Core.Models;
using MysteryDetective.Engine.Managers;
using System.Collections.Generic;

namespace MysteryDetective.Tests
{
    [TestClass]
    public class GameSessionTests
    {
        private GameSession CreateGame()
        {
            // Create mansion graph
            Graph graph = new Graph();

            graph.AddVertex("R01");
            graph.AddVertex("R02");
            graph.AddVertex("R03");

            graph.AddEdge("R01", "R02", 2);
            graph.AddEdge("R02", "R03", 3);

            // Create case data
            CaseData currentCase = new CaseData();

            currentCase.CaseId = "CASE001";
            currentCase.Title = "Test Case";
            currentCase.Description = "Testing game session";

            currentCase.Suspects = new List<SuspectData>();

            currentCase.Clues = new List<ClueData>();

            currentCase.Clues.Add(new ClueData
            {
                Id = "C01",
                Name = "Broken Glass",
                Description = "A piece of broken glass",
                FoundAt = "R02"
            });

            // Create game session
            GameSession game = new GameSession(
                currentCase,
                graph,
                "R01"
            );

            return game;
        }

        [TestMethod]
        public void MovePlayer_ValidRoom_ReturnsTrue()
        {
            GameSession game = CreateGame();

            bool result = game.MovePlayer("R02");

            Assert.IsTrue(result);
            Assert.AreEqual("R02", game.Player.CurrentRoomId);
        }

        [TestMethod]
        public void MovePlayer_InvalidRoom_ReturnsFalse()
        {
            GameSession game = CreateGame();

            bool result = game.MovePlayer("R03");

            Assert.IsFalse(result);
            Assert.AreEqual("R01", game.Player.CurrentRoomId);
        }

        [TestMethod]
        public void UndoMove_ReturnsToPreviousRoom()
        {
            GameSession game = CreateGame();

            game.MovePlayer("R02");

            bool result = game.UndoMove();

            Assert.IsTrue(result);
            Assert.AreEqual("R01", game.Player.CurrentRoomId);
        }

        [TestMethod]
        public void CollectClue_CorrectRoom_ReturnsTrue()
        {
            GameSession game = CreateGame();

            game.MovePlayer("R02");

            bool result = game.CollectClue("C01");

            Assert.IsTrue(result);
            Assert.AreEqual(1, game.Player.CollectedClues);
        }

        [TestMethod]
        public void CollectClue_DuplicateClue_ReturnsFalse()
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
