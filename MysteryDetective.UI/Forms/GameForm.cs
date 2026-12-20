using System;
using System.Drawing;
using System.Windows.Forms;
using MysteryDetective.Engine.Managers;
using MysteryDetective.Core.Models;

namespace MysteryDetective.UI
{
    public class GameForm : Form
    {
        private GameSession gameSession;

        private Label caseTitleLabel;
        private Label locationLabel;
        private Label clueCountLabel;
        private Label statusLabel;

        private FlowLayoutPanel roomsPanel;
        private FlowLayoutPanel cluesPanel;
        private FlowLayoutPanel suspectsPanel;

        private Button undoButton;

        private bool completionMessageShown = false;

        private string[] roomIds =
        {
            "R01", "R02", "R03", "R04",
            "R05", "R06", "R07", "R08"
        };

        private string[] roomNames =
        {
            "Entrance Hall",
            "Living Room",
            "Kitchen",
            "Library",
            "Dining Room",
            "Study Room",
            "Master Bedroom",
            "Conservatory"
        };

        private Color backgroundColor =
            Color.FromArgb(17, 21, 32);

        private Color cardColor =
            Color.FromArgb(29, 35, 49);

        private Color goldColor =
            Color.FromArgb(190, 151, 83);

        private Color textColor =
            Color.FromArgb(235, 231, 220);

        public GameForm(GameSession session)
        {
            if (session == null)
                throw new ArgumentNullException("session");

            gameSession = session;

            CreateDashboard();
            RefreshDashboard();
        }

        // MAIN DASHBOARD

        private void CreateDashboard()
        {
            this.Text = "Mystery Detective | Investigation";
            this.ClientSize = new Size(1200, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = backgroundColor;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Font = new Font("Segoe UI", 10);

            // TOP HEADER

            Panel header = new Panel();
            header.Location = new Point(0, 0);
            header.Size = new Size(1200, 115);
            header.BackColor = Color.FromArgb(12, 16, 26);

            Label gameTitle = new Label();
            gameTitle.Text = "MYSTERY DETECTIVE";
            gameTitle.Font = new Font(
                "Georgia", 23, FontStyle.Bold);
            gameTitle.ForeColor = goldColor;
            gameTitle.Location = new Point(30, 18);
            gameTitle.Size = new Size(500, 40);

            caseTitleLabel = new Label();
            caseTitleLabel.Text = "CASE INVESTIGATION";
            caseTitleLabel.Font = new Font(
                "Segoe UI", 11, FontStyle.Bold);
            caseTitleLabel.ForeColor = textColor;
            caseTitleLabel.Location = new Point(33, 65);
            caseTitleLabel.Size = new Size(650, 25);

            Label chapterLabel = new Label();
            chapterLabel.Text = "CONFIDENTIAL CASE FILE";
            chapterLabel.Font = new Font(
                "Segoe UI", 9, FontStyle.Bold);
            chapterLabel.ForeColor = goldColor;
            chapterLabel.TextAlign = ContentAlignment.MiddleRight;
            chapterLabel.Location = new Point(850, 35);
            chapterLabel.Size = new Size(310, 30);

            header.Controls.Add(gameTitle);
            header.Controls.Add(caseTitleLabel);
            header.Controls.Add(chapterLabel);

            this.Controls.Add(header);

            // LEFT CARD: MANSION ROOMS

            Panel roomsCard = CreateCard(
                "MANSION ROOMS",
                new Point(25, 140),
                new Size(345, 555));

            roomsPanel = new FlowLayoutPanel();
            roomsPanel.Location = new Point(15, 55);
            roomsPanel.Size = new Size(315, 420);
            roomsPanel.BackColor = cardColor;
            roomsPanel.AutoScroll = true;
            roomsPanel.WrapContents = true;

            roomsCard.Controls.Add(roomsPanel);

            undoButton = CreateButton(
                "UNDO MOVEMENT",
                new Point(15, 490),
                new Size(315, 42),
                Color.FromArgb(105, 55, 65));

            undoButton.Click += UndoButton_Click;
            roomsCard.Controls.Add(undoButton);

            this.Controls.Add(roomsCard);

            // CENTER CARD: CURRENT LOCATION AND CLUES

            Panel investigationCard = CreateCard(
                "INVESTIGATION",
                new Point(390, 140),
                new Size(390, 555));

            locationLabel = new Label();
            locationLabel.Text = "Current Location";
            locationLabel.Font = new Font(
                "Georgia", 16, FontStyle.Bold);
            locationLabel.ForeColor = goldColor;
            locationLabel.Location = new Point(18, 58);
            locationLabel.Size = new Size(350, 40);

            Label locationHeading = new Label();
            locationHeading.Text = "YOUR CURRENT ROOM";
            locationHeading.Font = new Font(
                "Segoe UI", 9, FontStyle.Bold);
            locationHeading.ForeColor = Color.LightGray;
            locationHeading.Location = new Point(20, 35);
            locationHeading.Size = new Size(300, 20);

            clueCountLabel = new Label();
            clueCountLabel.Text = "Clues Collected: 0";
            clueCountLabel.Font = new Font(
                "Segoe UI", 11, FontStyle.Bold);
            clueCountLabel.ForeColor = textColor;
            clueCountLabel.Location = new Point(20, 110);
            clueCountLabel.Size = new Size(340, 30);

            Label cluesHeading = new Label();
            cluesHeading.Text = "EVIDENCE FOUND IN THIS ROOM";
            cluesHeading.Font = new Font(
                "Segoe UI", 10, FontStyle.Bold);
            cluesHeading.ForeColor = goldColor;
            cluesHeading.Location = new Point(20, 165);
            cluesHeading.Size = new Size(340, 25);

            cluesPanel = new FlowLayoutPanel();
            cluesPanel.Location = new Point(15, 200);
            cluesPanel.Size = new Size(355, 325);
            cluesPanel.BackColor = cardColor;
            cluesPanel.AutoScroll = true;
            cluesPanel.FlowDirection = FlowDirection.TopDown;
            cluesPanel.WrapContents = false;

            investigationCard.Controls.Add(locationHeading);
            investigationCard.Controls.Add(locationLabel);
            investigationCard.Controls.Add(clueCountLabel);
            investigationCard.Controls.Add(cluesHeading);
            investigationCard.Controls.Add(cluesPanel);

            this.Controls.Add(investigationCard);

            // RIGHT CARD: SUSPECTS

            Panel suspectsCard = CreateCard(
                "SUSPECT PROFILES",
                new Point(800, 140),
                new Size(375, 555));

            Label suspectInfo = new Label();
            suspectInfo.Text =
                "Investigate each suspect to complete the case.";
            suspectInfo.ForeColor = Color.LightGray;
            suspectInfo.Font = new Font("Segoe UI", 9);
            suspectInfo.Location = new Point(15, 45);
            suspectInfo.Size = new Size(340, 40);

            suspectsPanel = new FlowLayoutPanel();
            suspectsPanel.Location = new Point(15, 95);
            suspectsPanel.Size = new Size(345, 430);
            suspectsPanel.BackColor = cardColor;
            suspectsPanel.AutoScroll = true;
            suspectsPanel.FlowDirection = FlowDirection.TopDown;
            suspectsPanel.WrapContents = false;

            suspectsCard.Controls.Add(suspectInfo);
            suspectsCard.Controls.Add(suspectsPanel);

            this.Controls.Add(suspectsCard);

            // BOTTOM STATUS AREA

            Panel footer = new Panel();
            footer.Location = new Point(25, 715);
            footer.Size = new Size(1150, 60);
            footer.BackColor = Color.FromArgb(12, 16, 26);

            statusLabel = new Label();
            statusLabel.Text = "Investigation started.";
            statusLabel.Font = new Font(
                "Segoe UI", 10, FontStyle.Bold);
            statusLabel.ForeColor = goldColor;
            statusLabel.Location = new Point(20, 15);
            statusLabel.Size = new Size(1100, 30);

            footer.Controls.Add(statusLabel);
            this.Controls.Add(footer);
        }

        // CREATE DASHBOARD CARD

        private Panel CreateCard(
            string heading,
            Point location,
            Size size)
        {
            Panel card = new Panel();

            card.Location = location;
            card.Size = size;
            card.BackColor = cardColor;

            Label title = new Label();
            title.Text = heading;
            title.Font = new Font(
                "Segoe UI", 13, FontStyle.Bold);
            title.ForeColor = goldColor;
            title.Location = new Point(15, 12);
            title.Size = new Size(size.Width - 30, 30);

            Panel line = new Panel();
            line.Location = new Point(15, 43);
            line.Size = new Size(size.Width - 30, 2);
            line.BackColor = goldColor;

            card.Controls.Add(title);
            card.Controls.Add(line);

            return card;
        }

        // CREATE BUTTON

        private Button CreateButton(
            string text,
            Point location,
            Size size,
            Color buttonColor)
        {
            Button button = new Button();

            button.Text = text;
            button.Location = location;
            button.Size = size;
            button.BackColor = buttonColor;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = goldColor;
            button.FlatAppearance.BorderSize = 1;
            button.Font = new Font(
                "Segoe UI", 9, FontStyle.Bold);
            button.Cursor = Cursors.Hand;

            button.MouseEnter += delegate
            {
                button.BackColor = Color.FromArgb(
                    135, 100, 60);
            };

            button.MouseLeave += delegate
            {
                button.BackColor = buttonColor;
            };

            return button;
        }

        // REFRESH COMPLETE DASHBOARD

        private void RefreshDashboard()
        {
            string currentRoom =
                gameSession.Player.CurrentRoomId;

            string currentRoomName = GetRoomName(currentRoom);

            locationLabel.Text = currentRoomName;

            caseTitleLabel.Text =
                gameSession.CurrentCase.Title;

            clueCountLabel.Text =
                "Clues Collected: " +
                gameSession.Clues.GetCollectedCount() +
                " / " +
                gameSession.CurrentCase.Clues.Count;

            RefreshRoomsPanel();
            RefreshCluesPanel();
            RefreshSuspectsPanel();
        }

        // GET ROOM NAME

        private string GetRoomName(string roomId)
        {
            for (int i = 0; i < roomIds.Length; i++)
            {
                if (roomIds[i] == roomId)
                    return roomNames[i];
            }

            return roomId;
        }

        // DISPLAY ROOMS

        private void RefreshRoomsPanel()
        {
            roomsPanel.Controls.Clear();

            string currentRoom =
                gameSession.Player.CurrentRoomId;

            for (int i = 0; i < roomIds.Length; i++)
            {
                Button roomButton = CreateButton(
                    roomNames[i],
                    new Point(0, 0),
                    new Size(135, 75),
                    roomIds[i] == currentRoom
                    ? Color.FromArgb(105, 75, 35)
                    : Color.FromArgb(43, 51, 68));

                roomButton.Tag = roomIds[i];

                roomButton.Text =
                    roomNames[i] + "\n" + roomIds[i];

                roomButton.Margin = new Padding(8);

                roomButton.Click += RoomButton_Click;

                roomsPanel.Controls.Add(roomButton);
            }
        }

        // PLAYER MOVEMENT

        private void RoomButton_Click(
            object sender,
            EventArgs e)
        {
            Button clickedButton = sender as Button;

            if (clickedButton == null)
                return;

            string destinationRoomId =
                clickedButton.Tag.ToString();

            bool moved =
                gameSession.MovePlayer(destinationRoomId);

            if (moved)
            {
                statusLabel.Text =
                    "You entered " +
                    GetRoomName(destinationRoomId) + ".";
            }
            else
            {
                statusLabel.Text =
                    "You cannot move to that room from here.";
            }

            RefreshDashboard();
        }

        // UNDO MOVEMENT

        private void UndoButton_Click(
            object sender,
            EventArgs e)
        {
            bool undone = gameSession.UndoMove();

            if (undone)
            {
                statusLabel.Text =
                    "You returned to your previous room.";
            }
            else
            {
                statusLabel.Text =
                    "No previous movement available.";
            }

            RefreshDashboard();
        }

        // DISPLAY AVAILABLE CLUES

        private void RefreshCluesPanel()
        {
            cluesPanel.Controls.Clear();

            string currentRoom =
                gameSession.Player.CurrentRoomId;

            var availableClues =
                gameSession.Clues.GetCluesInRoom(currentRoom);

            if (availableClues.Count == 0)
            {
                Label emptyLabel = new Label();

                emptyLabel.Text =
                    "No evidence available here.";

                emptyLabel.ForeColor = Color.LightGray;
                emptyLabel.Font = new Font(
                    "Segoe UI", 10);
                emptyLabel.AutoSize = true;
                emptyLabel.Margin = new Padding(10);

                cluesPanel.Controls.Add(emptyLabel);
            }

            foreach (ClueData clue in availableClues)
            {
                Button clueButton = CreateButton(
                    "COLLECT  |  " + clue.Name,
                    new Point(0, 0),
                    new Size(315, 55),
                    Color.FromArgb(48, 85, 70));

                clueButton.Tag = clue.Id;
                clueButton.Margin = new Padding(8);

                clueButton.Click += CollectClue_Click;

                cluesPanel.Controls.Add(clueButton);
            }
        }

        // COLLECT CLUE

        private void CollectClue_Click(
            object sender,
            EventArgs e)
        {
            Button clickedButton = sender as Button;

            if (clickedButton == null)
                return;

            string clueId = clickedButton.Tag.ToString();

            bool collected =
                gameSession.CollectClue(clueId);

            if (collected)
            {
                statusLabel.Text =
                    "New evidence added to your investigation.";

                CheckCaseCompletion();
            }
            else
            {
                statusLabel.Text =
                    "Unable to collect this evidence.";
            }

            RefreshDashboard();
        }

        // DISPLAY SUSPECTS

        private void RefreshSuspectsPanel()
        {
            suspectsPanel.Controls.Clear();

            foreach (SuspectData suspect
                in gameSession.CurrentCase.Suspects)
            {
                bool alreadyInterrogated =
                    gameSession.Investigation.Suspects
                    .IsInterrogated(suspect.Id);

                Button suspectButton = CreateButton(
                    alreadyInterrogated
                    ? suspect.Name + "  |  COMPLETED"
                    : "INTERROGATE  |  " + suspect.Name,
                    new Point(0, 0),
                    new Size(315, 65),
                    alreadyInterrogated
                    ? Color.FromArgb(65, 75, 65)
                    : Color.FromArgb(75, 49, 67));

                suspectButton.Tag = suspect.Id;
                suspectButton.Margin = new Padding(8);
                suspectButton.Enabled = !alreadyInterrogated;

                suspectButton.Click += SuspectButton_Click;

                suspectsPanel.Controls.Add(suspectButton);
            }
        }

        // INTERROGATE SUSPECT

        private void SuspectButton_Click(
            object sender,
            EventArgs e)
        {
            Button clickedButton = sender as Button;

            if (clickedButton == null)
                return;

            string suspectId =
                clickedButton.Tag.ToString();

            bool interrogated =
                gameSession.InterrogateSuspect(suspectId);

            if (interrogated)
            {
                foreach (SuspectData suspect
                    in gameSession.CurrentCase.Suspects)
                {
                    if (suspect.Id == suspectId)
                    {
                        MessageBox.Show(
                            suspect.Name + "\n\n" +
                            suspect.Description,
                            "Suspect Interrogation",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        break;
                    }
                }

                statusLabel.Text =
                    "Suspect interrogation completed.";

                CheckCaseCompletion();
            }
            else
            {
                statusLabel.Text =
                    "This suspect has already been interrogated.";
            }

            RefreshDashboard();
        }

        // CHECK CASE COMPLETION

        private void CheckCaseCompletion()
        {
            if (gameSession.Progression.IsCaseCompleted
                && !completionMessageShown)
            {
                completionMessageShown = true;

                MessageBox.Show(
                    "All clues have been collected and all suspects interrogated!\n\n" +
                    "Investigation completed successfully!",
                    "CASE COMPLETED",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                statusLabel.Text =
                    "CASE COMPLETED - Investigation successful!";
            }
        }
    }
}

