using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Card_Match_Game
{
    public partial class Form1 : Form
    {
        int totalPairs = 0;
        int matchedPairs = 0;
        List<Image> cardPool = new List<Image>();
        List<Image> gameCards = new List<Image>();
        Image cardBack;
        PictureBox firstClicked = null;
        PictureBox secondClicked = null;
        int gameTime = 0;
        int totalMoves = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void CreateBoard(int rows, int cols)
        {
            firstClicked = null;
            secondClicked = null;
            flipTimer.Stop();

            gamePanel.Controls.Clear();

            totalPairs = (rows * cols) / 2;
            matchedPairs = 0;

            gameTime = 0;
            lblTimer.Text = "時間: 0 秒";
            timer1.Stop();

            totalMoves = 0;
            lblFlips.Text = "翻牌: 0 次";

            progressBar1.Maximum = totalPairs;
            progressBar1.Value = 0;

            string difficultyName = "";
            if (rows == 4 && cols == 4)
            {
                difficultyName = "Easy";
            }
            else if (rows == 4 && cols == 6)
            {
                difficultyName = "Medium";
            }
            else if (rows == 6 && cols == 6)
            {
                difficultyName = "Hard";
            }

            lblDifficulty.Text = $"難度: {difficultyName}";

            Random rng = new Random();

            List<Image> selectedCards = cardPool.OrderBy(x => rng.Next()).Take(totalPairs).ToList();

            gameCards.Clear();
            gameCards.AddRange(selectedCards);
            gameCards.AddRange(selectedCards);

            int n = gameCards.Count;
            while (n > 1)
            {
                n--;
                int k = rng.Next(n + 1);
                Image temp = gameCards[k];
                gameCards[k] = gameCards[n];
                gameCards[n] = temp;
            }

            int cardIndex = 0;

            int cardWidth = 80;
            int cardHeight = 120;
            int spacing = 10;
            int startX = 20;
            int startY = 20;

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    Panel cardContainer = new Panel();
                    cardContainer.Width = cardWidth;
                    cardContainer.Height = cardHeight;
                    cardContainer.Left = startX + c * (cardWidth + spacing);
                    cardContainer.Top = startY + r * (cardHeight + spacing);
                    cardContainer.BackColor = Color.Transparent;

                    PictureBox pic = new PictureBox();
                    pic.Width = cardWidth - 8;
                    pic.Height = cardHeight - 8;
                    pic.Left = 4;
                    pic.Top = 4;

                    pic.SizeMode = PictureBoxSizeMode.Zoom;
                    pic.Image = cardBack;
                    pic.Tag = gameCards[cardIndex];
                    cardIndex++;

                    pic.Click += new EventHandler(Card_Click);

                    cardContainer.Controls.Add(pic);
                    gamePanel.Controls.Add(cardContainer);
                }
            }

            int totalWidth = (cardWidth + spacing) * cols + startX * 2;
            int totalHeight = (cardHeight + spacing) * rows + startY * 2;

            int minWindowWidth = 450;
            totalWidth = Math.Max(totalWidth, minWindowWidth);

            gamePanel.Width = totalWidth;
            gamePanel.Height = totalHeight;

            int topOffset = menuStrip1.Height + infoPanel.Height;
            int bottomOffset = bottomPanel.Height;

            gamePanel.Location = new Point(0, topOffset);

            this.ClientSize = new Size(totalWidth, totalHeight + topOffset + bottomOffset);

            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Rectangle screenArea = Screen.PrimaryScreen.WorkingArea;
            if (this.Width > screenArea.Width)
            {
                this.Width = screenArea.Width;
            }
            if (this.Height > screenArea.Height)
            {
                this.Height = screenArea.Height;
            }

            this.CenterToScreen();
        }

        private void Card_Click(object sender, EventArgs e)
        {
            PictureBox clickedCard = sender as PictureBox;

            if (clickedCard == null || clickedCard.Image != cardBack || secondClicked != null)
            {
                return;
            }

            if (!timer1.Enabled)
            {
                timer1.Start();
            }

            clickedCard.Image = (Image)clickedCard.Tag;

            System.Media.SoundPlayer flipSound = new System.Media.SoundPlayer(Properties.Resources.flip);
            flipSound.Play();

            if (firstClicked == null)
            {
                firstClicked = clickedCard;
                return;
            }

            secondClicked = clickedCard;

            totalMoves++;
            lblFlips.Text = $"翻牌: {totalMoves} 次";

            if (firstClicked.Tag == secondClicked.Tag)
            {
                firstClicked.Parent.BackColor = Color.Green;
                secondClicked.Parent.BackColor = Color.Green;
                System.Media.SoundPlayer successSound = new System.Media.SoundPlayer(Properties.Resources.success);
                successSound.Play();

                matchedPairs++;
                progressBar1.Value = matchedPairs;

                if (matchedPairs == totalPairs)
                {
                    timer1.Stop();
                }
            }
            else
            {
                firstClicked.Parent.BackColor = Color.Red;
                secondClicked.Parent.BackColor = Color.Red;
                System.Media.SoundPlayer failSound = new System.Media.SoundPlayer(Properties.Resources.fail);
                failSound.Play();
            }

            flipTimer.Start();
        }

        private void UpdateDifficultyMenu(ToolStripMenuItem selectedMenu)
        {
            easyToolStripMenuItem.Checked = false;
            mediumToolStripMenuItem.Checked = false;
            hardToolStripMenuItem.Checked = false;

            selectedMenu.Checked = true;
        }

        private void easyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UpdateDifficultyMenu(easyToolStripMenuItem);
            CreateBoard(4, 4);
        }

        private void mediumToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UpdateDifficultyMenu(mediumToolStripMenuItem);
            CreateBoard(4, 6);
        }

        private void hardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UpdateDifficultyMenu(hardToolStripMenuItem);
            CreateBoard(6, 6);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            LoadCardPool();

            easyToolStripMenuItem.PerformClick();
        }

        private void LoadCardPool()
        {
            for (int i = 1; i <= 52; i++)
            {
                Image img = (Image)Properties.Resources.ResourceManager.GetObject($"pic{i}");
                if (img != null)
                {
                    cardPool.Add(img);
                }
            }

            cardBack = Properties.Resources.back;
        }

        private void flipTimer_Tick(object sender, EventArgs e)
        {
            flipTimer.Stop();

            if (firstClicked.Tag == secondClicked.Tag)
            {
                if (matchedPairs == totalPairs)
                {
                    System.Media.SoundPlayer clearSound = new System.Media.SoundPlayer(Properties.Resources.clear);
                    clearSound.Play();

                    MessageBox.Show(
                        $"太厲害了！恭喜過關！\n\n難度：{lblDifficulty.Text}\n消耗時間：{gameTime} 秒\n翻牌次數：{totalMoves} 次", "遊戲結束",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
            else
            {
                firstClicked.Image = cardBack;
                secondClicked.Image = cardBack;
                firstClicked.Parent.BackColor = Color.Transparent;
                secondClicked.Parent.BackColor = Color.Transparent;
            }

            firstClicked = null;
            secondClicked = null;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            gameTime++;
            lblTimer.Text = $"時間: {gameTime} 秒";
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void restartToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (easyToolStripMenuItem.Checked)
            {
                easyToolStripMenuItem.PerformClick();
            }
            else if (mediumToolStripMenuItem.Checked)
            {
                mediumToolStripMenuItem.PerformClick();
            }
            else if (hardToolStripMenuItem.Checked)
            {
                hardToolStripMenuItem.PerformClick();
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "你確定要離開遊戲嗎？",
                "離開確認",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}
