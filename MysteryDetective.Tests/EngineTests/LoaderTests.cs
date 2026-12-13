using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using MysteryDetective.Core.Services;
using MysteryDetective.Core.DataStructures;

namespace MysteryDetective.Tests
{
    [TestClass]
    public class LoaderTests
    {
        // TEST 1: Mansion Loader should load rooms successfully
        [TestMethod]
        public void MansionLoader_ShouldLoadRoomsAndConnections()
        {
            string path = Path.GetTempFileName();

            try
            {
                string json = @"{
                    ""rooms"": [
                        {
                            ""id"": ""R01"",
                            ""name"": ""Entrance Hall"",
                            ""description"": ""Main entrance"",
                            ""doors"": [
                                {
                                    ""destinationRoomId"": ""R02"",
                                    ""travelTime"": 2
                                }
                            ]
                        },
                        {
                            ""id"": ""R02"",
                            ""name"": ""Living Room"",
                            ""description"": ""A large room"",
                            ""doors"": [
                                {
                                    ""destinationRoomId"": ""R01"",
                                    ""travelTime"": 2
                                }
                            ]
                        }
                    ]
                }";

                File.WriteAllText(path, json);

                MansionLoader loader = new MansionLoader();

                Graph graph = loader.LoadGraph(path);

                Assert.AreEqual(2, graph.GetVertexCount());
            }
            finally
            {
                File.Delete(path);
            }
        }


        // TEST 2: Mansion Loader should reject missing destination room
        [TestMethod]
        public void MansionLoader_ShouldRejectMissingDestination()
        {
            string path = Path.GetTempFileName();

            try
            {
                string json = @"{
                    ""rooms"": [
                        {
                            ""id"": ""R01"",
                            ""name"": ""Entrance Hall"",
                            ""description"": ""Main entrance"",
                            ""doors"": [
                                {
                                    ""destinationRoomId"": ""R99"",
                                    ""travelTime"": 2
                                }
                            ]
                        }
                    ]
                }";

                File.WriteAllText(path, json);

                MansionLoader loader = new MansionLoader();

                bool exceptionThrown = false;

                try
                {
                    loader.LoadGraph(path);
                }
                catch (InvalidOperationException)
                {
                    exceptionThrown = true;
                }

                Assert.IsTrue(
                    exceptionThrown,
                    "Expected InvalidOperationException was not thrown."
                );
            }
            finally
            {
                File.Delete(path);
            }
        }


        // TEST 3: Case Loader should reject unknown clue room
        [TestMethod]
        public void CaseLoader_ShouldRejectUnknownClueRoom()
        {
            string path = Path.GetTempFileName();

            try
            {
                string json = @"{
                    ""caseId"": ""CASE001"",
                    ""title"": ""Test Case"",
                    ""description"": ""Testing clue validation"",
                    ""suspects"": [],
                    ""clues"": [
                        {
                            ""id"": ""C01"",
                            ""name"": ""Broken Glass"",
                            ""description"": ""Glass found in the room"",
                            ""foundAt"": ""R99""
                        }
                    ]
                }";

                File.WriteAllText(path, json);

                Graph graph = new Graph();

                graph.AddVertex("R01");

                CaseLoader loader = new CaseLoader();

                bool exceptionThrown = false;

                try
                {
                    loader.LoadCase(path, graph);
                }
                catch (InvalidOperationException)
                {
                    exceptionThrown = true;
                }

                Assert.IsTrue(
                    exceptionThrown,
                    "Expected InvalidOperationException was not thrown."
                );
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
