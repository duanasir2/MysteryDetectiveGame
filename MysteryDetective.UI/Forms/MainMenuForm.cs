using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

using MysteryDetective.Core.Services;
using MysteryDetective.Engine.Managers;

namespace MysteryDetective.UI
{
    public class MainMenuForm : Form
    {
        private Label titleLabel;
        private Label subtitleLabel;
        private Label descriptionLabel;

        private Button newGameButton;
        private Button continueButton;
        private Button exitButton;

        private Panel menuPanel;

        public MainMenuForm()
        {
            CreateMenu();
        }

        private void CreateMenu()
        {
            this.Text = "Mystery Detective";
            this.ClientSize = new Size(1100, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(17, 19, 29);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            menuPanel = new Panel();
            menuPanel.Size = new Size(1100, 700);
            menuPanel.Location = new Point(0, 0);
            menuPanel.BackColor = Color.FromArgb(17, 19, 29);

            titleLabel = new Label();
            titleLabel.Text = "MYSTERY";
            titleLabel.Font = new Font(
                "Georgia", 42, FontStyle.Bold
            );
            titleLabel.ForeColor = Color.FromArgb(218, 185, 125);
            titleLabel.Size = new Size(700, 65);
            titleLabel.Location = new Point(200, 105);
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;

            subtitleLabel = new Label();
            subtitleLabel.Text = "D E T E C T I V E";
            subtitleLabel.Font = new Font(
                "Georgia", 19, FontStyle.Regular
            );
            subtitleLabel.ForeColor = Color.White;
            subtitleLabel.Size = new Size(700, 45);
            subtitleLabel.Location = new Point(200, 175);
            subtitleLabel.TextAlign = ContentAlignment.MiddleCenter;

            descriptionLabel = new Label();
            descriptionLabel.Text =
                "Every clue tells a story. Every suspect hides a secret.";
            descriptionLabel.Font = new Font("Georgia", 11);
            descriptionLabel.ForeColor =
                Color.FromArgb(170, 170, 180);
            descriptionLabel.Size = new Size(700, 35);
            descriptionLabel.Location = new Point(200, 230);
            descriptionLabel.TextAlign = ContentAlignment.MiddleCenter;

            newGameButton = CreateButton("NEW GAME", 320);
            continueButton = CreateButton("CONTINUE", 390);
            exitButton = CreateButton("EXIT GAME", 460);

            newGameButton.Click += NewGameButton_Click;
            continueButton.Click += ContinueButton_Click;
            exitButton.Click += ExitButton_Click;

            menuPanel.Controls.Add(titleLabel);
            menuPanel.Controls.Add(subtitleLabel);
            menuPanel.Controls.Add(descriptionLabel);
            menuPanel.Controls.Add(newGameButton);
            menuPanel.Controls.Add(continueButton);
            menuPanel.Controls.Add(exitButton);

            this.Controls.Add(menuPanel);

            this.Paint += MainMenuForm_Paint;
        }

        private Button CreateButton(string text, int top)
        {
            Button button = new Button();

            button.Text = text;
            button.Size = new Size(280, 52);
            button.Location = new Point(410, top);

            button.Font = new Font(
                "Georgia", 11, FontStyle.Bold
            );

            button.BackColor = Color.FromArgb(105, 76, 53);
            button.ForeColor = Color.FromArgb(245, 232, 207);

            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor =
                Color.FromArgb(190, 155, 100);
            button.FlatAppearance.BorderSize = 1;

            button.Cursor = Cursors.Hand;

            button.MouseEnter += (s, e) =>
            {
                button.BackColor = Color.FromArgb(145, 105, 65);
            };

            button.MouseLeave += (s, e) =>
            {
                button.BackColor = Color.FromArgb(105, 76, 53);
            };

            return button;
        }

        private void MainMenuForm_Paint(
            object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            using (Pen pen = new Pen(
                Color.FromArgb(110, 155, 120, 80), 2))
            {
                g.DrawRectangle(pen, 25, 25, 1048, 648);
            }

            using (Pen pen = new Pen(
                Color.FromArgb(65, 155, 120, 80), 1))
            {
                g.DrawRectangle(pen, 35, 35, 1028, 628);
            }

            using (Pen pen = new Pen(
                Color.FromArgb(190, 155, 100), 2))
            {
                g.DrawLine(pen, 430, 290, 670, 290);
            }
        }

        private void NewGameButton_Click(
            object sender, EventArgs e)
        {
            try
            {
                string basePath =
                    AppDomain.CurrentDomain.BaseDirectory;

                string caseFolder =
                    Path.Combine(basePath, "Cases");

                string mansionPath =
                    Path.Combine(caseFolder, "mansion.json");

                string casePath =
                    Path.Combine(caseFolder, "case.json");

                if (!File.Exists(mansionPath))
                {
                    MessageBox.Show("mansion.json was not found.");
                    return;
                }

                if (!File.Exists(casePath))
                {
                    MessageBox.Show("case.json was not found.");
                    return;
                }

                MansionLoader mansionLoader =
                    new MansionLoader();

                var mansionGraph =
                    mansionLoader.LoadGraph(mansionPath);

                CaseLoader caseLoader =
                    new CaseLoader();

                var currentCase =
                    caseLoader.LoadCase(casePath, mansionGraph);

                GameSession gameSession = new GameSession(
                    currentCase, mansionGraph, "R01"
                );

                GameForm gameForm =
                    new GameForm(gameSession);

                gameForm.FormClosed += (s, args) =>
                {
                    this.Close();
                };

                gameForm.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to start game:\n" + ex.Message,
                    "Game Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void ContinueButton_Click(
            object sender, EventArgs e)
        {
            MessageBox.Show(
                "Continue feature will be added later."
            );
        }

        private void ExitButton_Click(
            object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
