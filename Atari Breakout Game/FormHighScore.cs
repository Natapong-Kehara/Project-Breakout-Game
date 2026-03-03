using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Atari_Breakout_Game
{
    public partial class FormHighScore : Form
    {
        public FormHighScore()
        {
            InitializeComponent();
        }

        private void FormHighScore_Load(object sender, EventArgs e)
        {
            ShowHighscores();
        }
        private void ShowHighscores()
        {
            string Name = "Player"+Environment.NewLine;
            string scoreN = "Score" + Environment.NewLine; 
            try
            {
                // อ่านข้อมูลจากแฟ้ม Highscores.txt
                List<string> highscores = File.ReadAllLines("Highscores.txt").ToList();

                // เรียงลำดับคะแนนและชื่อผู้เล่นตามคะแนน
                highscores.Sort((a, b) =>
                {
                    int scoreA, scoreB;
                    string[] splitA = a.Split(':');
                    string[] splitB = b.Split(':');

                    // ตรวจสอบว่าสตริงที่แยกออกมามีสองส่วนหรือไม่
                    if (splitA.Length == 2 && splitB.Length == 2)
                    {
                        // แปลงสตริงที่เป็นคะแนนเป็นตัวเลขและเปรียบเทียบ
                        if (int.TryParse(splitA[1].Trim(), out scoreA) && int.TryParse(splitB[1].Trim(), out scoreB))
                        {
                            return scoreB.CompareTo(scoreA);
                        }
                    }

                    // หากไม่สามารถแปลงเป็นตัวเลขได้หรือข้อมูลไม่ครบถ้วน ให้คืนค่า 0
                    return 0;
                });

                // แสดงผลลัพธ์ใน ListBox
                foreach (string highscore in highscores.Take(5))
                {
                    // ถอดรหัสข้อมูลก่อนแสดงผล
                    string decodedHighscore = Decode(highscore);
                    string[] parts = decodedHighscore.Split(':');
                    if (parts.Length == 2)
                    {
                        Name += parts[0]+Environment.NewLine;    // ชื่อผู้เล่น
                        scoreN += parts[1]+Environment.NewLine;  // คะแนน
                    }

                }
            }
            catch (Exception ex)
            {
                // แสดงข้อความข้อผิดพลาดหากเกิดข้อผิดพลาดในการอ่านข้อมูล
                MessageBox.Show("Error reading highscores: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            labelName.Text = Name;
            labelScore.Text = scoreN;
        }
        // ฟังก์ชันถอดรหัสข้อมูลด้วย Shift Cipher
        private string Decode(string input)
        {
            StringBuilder decoded = new StringBuilder();
            foreach (char character in input)
            {
                if (char.IsLetter(character))
                {
                    char shifted = (char)(character - 11);
                    if ((char.IsLower(character) && shifted < 'a') || (char.IsUpper(character) && shifted < 'A'))
                    {
                        shifted = (char)(character + (26 - 11));
                    }
                    decoded.Append(shifted);
                }
                else
                {
                    decoded.Append(character);
                }
            }
            return decoded.ToString();
        }

        private void labelName_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void labelScore_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void FormHighScore_MouseClick(object sender, MouseEventArgs e)
        {
            Close();
        }

        private void FormHighScore_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                Close();
            }
            else if (e.KeyCode == Keys.Enter)
            {
                Close();
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
