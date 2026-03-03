using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;
using Microsoft.VisualBasic;
using System.IO;

namespace Atari_Breakout_Game
{
    public partial class Form1Ball : Form

    {
        private SoundPlayer _handhit = null;
        private SoundPlayer _blockhit = null;
        private SoundPlayer _scenehit = null;
        private SoundPlayer _fall = null;
        bool goleft, goright, isGameover;
        bool Re=false;
        bool game=false;
        int hit = 0;

        int score, ballx, bally, playerSpeed,Life,Level;

        Random rnd = new Random();


        PictureBox[] blockArray;


        public Form1Ball()
        {
            InitializeComponent();
            setupGame();
            _handhit = new SoundPlayer(Properties.Resources.handhit);
            _blockhit = new SoundPlayer(Properties.Resources.blockhit);
            _fall = new SoundPlayer(Properties.Resources.fall);
            _scenehit = new SoundPlayer(Properties.Resources.scenehit);

        }
        public string player;

        private void setupGame()
        {
            isGameover = false;
            score = 0;
            Life = 4;
            Level = 0;
            Ball.Location = new Point(955, 646);
            
            playerSpeed = 15;
            labelScore.Text = score.ToString();
            labelLife.Text = "3";
            labelLevel.Text = "Level:"+Level.ToString();
            labelTxt.Text = "Click To Start";
            GameTimer.Start();
        }

        private void gameOver(string message)
        {
            labelTxt.Visible = true;
            labelTxt.Location = new Point(0, 376);
            labelLife.Text = "0";
            isGameover = true;
            GameTimer.Stop();

            labelTxt.Text = message;

            labelTxt.Text= "Congratulations:"+player+"  score:"+score.ToString();

            SaveHighscore(player, score);

        }
        private void removeBlocks()
        {
            foreach (PictureBox x in blockArray)
            {
                this.Controls.Remove(x);
            }
        }

        private void SaveHighscore(string player, int score)
        {
            // สร้างข้อมูลคะแนนและชื่อผู้เล่น
            string highscoreData = $"{player}:{score}";

            // เข้ารหัสข้อมูลก่อนการบันทึกลงในไฟล์
            highscoreData = Encode(highscoreData);

            // เปิดหรือสร้างแฟ้มข้อมูล Highscores.txt เพื่อบันทึกข้อมูล
            using (StreamWriter writer = new StreamWriter("Highscores.txt", true))
            {
                writer.WriteLine(highscoreData);
            }
            if (Re == false)
            {
                DialogResult r = MessageBox.Show("You Want To restart game??", "Exit Game?", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (r == DialogResult.Yes)
                {
                    removeBlocks();
                    setupGame();
                }
                else
                {
                    FormHighScore option = new FormHighScore();
                    option.ShowDialog();
                    game = true;
                    Close();
                }
            }
            else
            {
                FormHighScore option = new FormHighScore();
                option.ShowDialog();
                Close();
            }
        }

        private void PlaceBlocks()

        {
            ballx = 0;
            bally = 0;
            hit = 0;
            Level += 1;
            blockArray = new PictureBox[104];

            int a = 0;
            int b = 0;

            int top = 70;
            int left = 12;

            for (int i = 0; i < blockArray.Length; i++)
            {
                blockArray[i] = new PictureBox();
                blockArray[i].Height = 22;
                blockArray[i].Width = 67;
                blockArray[i].Tag = "Blocks";
                b++;
                if ((b<=13))
                {
                    blockArray[i].BackColor = Color.PaleVioletRed;
                }
                else if ((b <= 26))
                {
                    blockArray[i].BackColor = Color.Red;
                }
                else if ((b <= 39))
                {
                    blockArray[i].BackColor = Color.OrangeRed;
                }
                else if ((b <= 52))
                {
                    blockArray[i].BackColor = Color.Yellow;
                }
                else if ((b <= 65))
                {
                    blockArray[i].BackColor = Color.Lime;
                }
                else if ((b <= 78))
                {
                    blockArray[i].BackColor = Color.MidnightBlue;
                }
                else if ((b <= 91))
                {
                    blockArray[i].BackColor = Color.SlateBlue;
                }
                else if ((b <= 104))
                {
                    blockArray[i].BackColor = Color.Cyan;
                }
                
                if (a == 13)
                {
                    top = top + 29;
                    left = 12;
                    a = 0;
                }

                if (a < 13)
                {
                    a++;
                    blockArray[i].Left = left;
                    blockArray[i].Top = top;
                    this.Controls.Add(blockArray[i]);
                    left = left + 73;
                }

            }
        }

        private void labelTxt_Click(object sender, EventArgs e)
        {
            if (Ball.Top > 643)
            {
                Ball.Left = 643;
                Ball.Top = 193;

                ballx = (3);
                bally = (Level + 6);

                labelTxt.Text = "";
                labelTxt.Visible = false;
                Life = Life - 1;
                hit = 0;
            }
        }

        private void Form1Ball_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (game == false)
            {
                Re = true;
                gameOver("GameOver");
                Close();
            }
        }

        private void MainGameTimerEvent(object sender, EventArgs e)
        {
            labelLevel.Text = "Level:" + Level.ToString();
            if (Life == 4)
            {
                labelLife.Text = "3";
            }
            else
            {
                labelLife.Text = Life.ToString();
            }

            labelScore.Text = score.ToString();
            if (goleft == true && Player.Left > 0)
            {
                Player.Left -= playerSpeed;
            }

            if(goright == true && Player.Left < 878)
            {
                Player.Left += playerSpeed;
            }

            Ball.Left += ballx;
            Ball.Top += bally;

            if ((Ball.Left<0 ||Ball.Left>957)&&(Ball.Top<643))
            {
                ballx = -ballx;
                _scenehit.Play();
            }
            if (Ball.Top <0)
            {
                bally= -bally;
                _scenehit.Play();
            }
            if (Ball.Bounds.IntersectsWith(Player.Bounds))
            {
                bally = rnd.Next((Level+(6)),(Level+(8)) ) * -1;
                
                if(ballx < 0)
                {
                    ballx= rnd.Next(6, 8) * -1;
                }
                else
                {
                    ballx=rnd.Next(6, 8);
                }
                _handhit.Play();
                hit += 1;
            }
            if(hit > 0)
            {
                foreach (Control x in this.Controls)
                {
                    if (x is PictureBox && (string)x.Tag == "Blocks")
                    {
                        if (Ball.Bounds.IntersectsWith(x.Bounds))
                        {
                            score += 1;

                            bally = -bally;

                            this.Controls.Remove(x);
                            _blockhit.Play();
                        }
                    }
                }
            }
            
            // เช็คว่า PictureBox ที่มี Tag เป็น "Blocks" หมดหรือไม่
            bool noBlocksLeft = !this.Controls.OfType<PictureBox>().Any(x => (string)x.Tag == "Blocks");

            // เรียกใช้เมทอด PlaceBlocks() เมื่อไม่มี PictureBox ที่มี Tag เป็น "Blocks" ใน Controls
            if (noBlocksLeft)
            {
                PlaceBlocks();
            }
            if (Ball.Top > 660)
            {
                _fall.Play();
                Ball.Left = 955;
                Ball.Top = 646;
                ballx = 0;
                bally = 0;
            }

            if ((Ball.Top > 647) && (Life == 1))
            {
                
                gameOver("GameOver");
            }


        }

        private void Game_MouseMove(object sender, MouseEventArgs e)
        {
            Player.Left = e.X -(Player.Width/2);
        }
        private void Key_Down(object sender, KeyEventArgs e)
        {
            if((e.KeyCode == Keys.Left)||(e.KeyCode==Keys.A))
            {
                goleft = true;
            }
            if((e.KeyCode == Keys.Right)||(e.KeyCode == Keys.D))
            {
                goright = true;
            }
            if (e.KeyCode == Keys.Escape)
            {
                GameTimer.Stop();
                DialogResult r = MessageBox.Show("Exit Game?", "Game Paused", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (r == DialogResult.Yes)
                {
                    Ball.Top = 643;
                    Close();
                }
                else if (r == DialogResult.No)
                {
                    GameTimer.Start();
                }
            }
        }
        private void Mouse_Click(object sender, MouseEventArgs e)
        {
            if (Ball.Top > 643)
            {
                Ball.Left = 643;
                Ball.Top = 193;

                ballx = (3);
                bally = (Level + 6);

                labelTxt.Text = "";
                labelTxt.Visible = false;
                Life = Life - 1;
                hit = 0;
            }
        }

        private void Key_Up(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.Left) || (e.KeyCode == Keys.A))
            {
                goleft = false;
            }
            if ((e.KeyCode == Keys.Right) || (e.KeyCode == Keys.D))
            {
                goright = false;
            }
            if (e.KeyCode == Keys.Space)
            {
                if (Ball.Top > 643)
                {
                    Ball.Left = 643;
                    Ball.Top = 193;

                    ballx = (3);
                    bally = (Level + 6);

                    labelTxt.Text = "";
                    labelTxt.Visible = false;
                    Life = Life - 1;
                    hit = 0;
                }
            }
        }
        // ฟังก์ชันเข้ารหัสข้อมูลด้วย Shift Cipher
        private string Encode(string input)
        {
            StringBuilder encoded = new StringBuilder();
            foreach (char character in input)
            {
                if (char.IsLetter(character))
                {
                    char shifted = (char)(character + 11);
                    if ((char.IsLower(character) && shifted > 'z') || (char.IsUpper(character) && shifted > 'Z'))
                    {
                        shifted = (char)(character - (26 - 11));
                    }
                    encoded.Append(shifted);
                }
                else
                {
                    encoded.Append(character);
                }
            }
            return encoded.ToString();
        }


    }


}
