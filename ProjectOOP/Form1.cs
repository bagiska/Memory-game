using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjectOOP
{
    public partial class Form1 : Form
    {
        private MemoryGame game;
        private Button[] cardButtons;

        private int seconds;
        private bool isWaiting;

        private string[] minecraftImageNames =
        {
        "bee.jpg", "cow.jpg", "creeper.jpg", "diamond.jpg",
        "enderman.jpg", "gold.jpg", "ground.jpg", "oven.jpg",
        "pig.jpg", "pumpkin.jpg", "sheep.jpg", "skeleton.jpg",
        "steve.jpg", "tnt.jpg", "tree.jpg", "wood.jpg"
        };

        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.SelectedIndex = 0;
            timer1.Tick += timer1_Tick;

            closeTimer.Tick += CloseTimer_Tick;

            ResetGameState();
            endGameBtn.Enabled = false;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(comboBox1.SelectedItem.ToString(), out int pairCount))
            {
                return;
            }

            game = new MemoryGame(pairCount);
            game.StartNewGame();

            seconds = 0;
            isWaiting = false;

            CreateGameField(pairCount);
            UpdateAllCards();
            UpdateScoreLabels();

            endGameBtn.Enabled = true;
        }
        private void CreateGameField(int pairCount)
        {
            ClearGameGrid();

            GetGridParameters(pairCount, out int rows, out int cols, out Size panelSize);

            tableLayoutPanel1.RowCount = rows;
            tableLayoutPanel1.ColumnCount = cols;
            tableLayoutPanel1.Size = panelSize;
            tableLayoutPanel1.Location = new Point((ClientSize.Width - tableLayoutPanel1.Width) / 2, 250);

            AddGridStyles(rows, cols);
            CreateCardButtons(pairCount, cols);
        }
        private void ClearGameGrid()
        {
            tableLayoutPanel1.Controls.Clear();
            tableLayoutPanel1.RowStyles.Clear();
            tableLayoutPanel1.ColumnStyles.Clear();
        }
        private void GetGridParameters(int pairCount, out int rows, out int cols, out Size size)
        {
            rows = 1;
            cols = 2;
            size = new Size(250, 250);

            switch (pairCount)
            {
                case 1: rows = 1; cols = 2; size = new Size(220, 120); break;
                case 2: rows = 2; cols = 2; size = new Size(220, 220); break;
                case 3: rows = 2; cols = 3; size = new Size(320, 220); break;
                case 4: rows = 2; cols = 4; size = new Size(420, 220); break;
                case 5: rows = 2; cols = 5; size = new Size(520, 220); break;
                case 6: rows = 3; cols = 4; size = new Size(420, 320); break;
                case 7: rows = 2; cols = 7; size = new Size(720, 220); break;
                case 8: rows = 4; cols = 4; size = new Size(420, 420); break;
                case 9: rows = 3; cols = 6; size = new Size(620, 320); break;
                case 10: rows = 4; cols = 5; size = new Size(520, 420); break;
                case 11: rows = 4; cols = 6; size = new Size(620, 420); break;
                case 12: rows = 4; cols = 6; size = new Size(620, 420); break;
                case 13: rows = 4; cols = 7; size = new Size(720, 420); break;
                case 14: rows = 4; cols = 7; size = new Size(720, 420); break;
                case 15: rows = 3; cols = 10; size = new Size(800, 320); break;
                case 16: rows = 4; cols = 8; size = new Size(760, 420); break;
            }
        }
        private void AddGridStyles(int rows, int cols)
        {
            for (int i = 0; i < rows; i++)
            {
                tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / rows));
            }

            for (int i = 0; i < cols; i++)
            {
                tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / cols));
            }
        }

        private void CreateCardButtons(int pairCount, int cols)
        {
            cardButtons = new Button[pairCount * 2];

            for (int i = 0; i < cardButtons.Length; i++)
            {
                Button cardButton = new Button
                {
                    Dock = DockStyle.Fill,
                    Margin = new Padding(4),
                    FlatStyle = FlatStyle.Flat,
                    Tag = i,
                };

                cardButton.FlatAppearance.BorderSize = 0;
                cardButton.Click += CardButton_Click;

                cardButtons[i] = cardButton;
                tableLayoutPanel1.Controls.Add(cardButton, i % cols, i / cols);
            }
        }
        private void CardButton_Click(object sender, EventArgs e)
        {
            if (game == null || isWaiting)
            {
                return;
            }

            Button clickedButton = (Button)sender;
            if (clickedButton == null)
            {
                return;
            }

            int cardIndex = Convert.ToInt32(clickedButton.Tag);
            if (!game.OpenCard(cardIndex))
            {
                return;
            }

            UpdateCard(cardIndex);

            if (!timer1.Enabled)
            {
                timer1.Start();
            }

            if (!game.TwoCardsOpened())
            {
                UpdateStatsLabel();
                return;
            }

            if (game.CheckMatch())
            {
                UpdateAllCards();
                UpdateScoreLabels();

                if (game.IsGameFinished())
                {
                    timer1.Stop();
                    MessageBox.Show(
                        "Игра окончена!\n" +
                        "Время: " + seconds + " сек\n" +
                        "Ходы: " + game.GetMoves() + "\n" +
                        "Очки: " + game.GetScore(),
                        "Победа");
                }
            }
            else
            {
                CloseOpenedCardsWithDelay();
            }

            UpdateStatsLabel();
            UpdateScoreLabels();
        }
        private void CloseOpenedCardsWithDelay()
        {
            isWaiting = true;
            closeTimer.Start();
        }
        private void CloseTimer_Tick(object sender, EventArgs e)
        {
            closeTimer.Stop();

            game.CloseCards();
            UpdateAllCards();
            UpdateScoreLabels();
            isWaiting = false;
        }
        private void UpdateAllCards()
        {
            if (game == null || cardButtons == null)
            {
                return;
            }

            for (int i = 0; i < cardButtons.Length; i++)
            {
                UpdateCard(i);
            }
        }
        private void UpdateCard(int index)
        {
            Card card = game.GetCard(index);
            Button btn = cardButtons[index];

            if (card.getIsMatched())
            {
                ShowCardImage(btn, card, Color.SeaGreen);
                btn.Enabled = false;
                return;
            }

            if (card.getIsFlipped())
            {
                ShowCardImage(btn, card, Color.MediumSlateBlue);
                return;
            }

            btn.BackgroundImage = null;
            btn.BackColor = Color.DarkSlateBlue;
            btn.Enabled = true;
        }
        private void ShowCardImage(Button btn, Card card, Color backColor)
        {
            string imagePath = GetCardImagePath(card);
            if (File.Exists(imagePath))
            {
                btn.BackgroundImage = Image.FromFile(imagePath);
                btn.BackgroundImageLayout = ImageLayout.Stretch;
            }

            btn.BackColor = backColor;
        }
        private string GetCardImagePath(Card card)
        {
            int id = card.getID();
            if (id < 0 || id >= minecraftImageNames.Length)
            {
                return "";
            }

            return Path.Combine(Application.StartupPath, "Images", minecraftImageNames[id]);
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            seconds++;
            UpdateStatsLabel();
        }

        private void UpdateStatsLabel()
        {
            if (game == null)
            {
                label3.Text = "Время: " + seconds + " сек";
                return;
            }

            label3.Text = "Время: " + seconds + " сек | Ходы: " + game.GetMoves();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            if (game == null)
            {
                MessageBox.Show("Игра еще не начата.");
                return;
            }

            timer1.Stop();

            DialogResult result = MessageBox.Show(
                "Вы точно хотите завершить игру?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                timer1.Start();
                return;
            }

            MessageBox.Show(
                "Игра завершена!\n" +
                "Время: " + seconds + " сек\n" +
                "Очки: " + game.GetScore() +
                "\nХоды: " + game.GetMoves(),
                "Результат");

            tableLayoutPanel1.Controls.Clear();
            game = null;
            cardButtons = null;
            ResetGameState();
            endGameBtn.Enabled = false;
        }
        private void UpdateScoreLabels()
        {
            if (game == null)
            {
                label4.Text = "Очки: 0";
                label5.Text = "Комбо: x1";
                return;
            }

            label4.Text = "Очки: " + game.GetScore();
            label5.Text = "Комбо: x" + game.GetCombo();
        }

        private void ResetGameState()
        {
            seconds = 0;
            isWaiting = false;
            label3.Text = "Время: 0 сек | Ходы: 0";
            label4.Text = "Очки: 0";
            label5.Text = "Комбо: x1";
        }
    }
}