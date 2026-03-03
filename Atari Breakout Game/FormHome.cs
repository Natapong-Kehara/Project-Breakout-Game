using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Atari_Breakout_Game
{
    public partial class FormHome : Form
    {
        public FormHome()
        {
            InitializeComponent();
        }

        private void RightButton_Click(object sender, EventArgs e)
        {
            if (labelChoose.Text == "1 Ball")
            {
                labelChoose.Text = "TestMode";
            }
            else
            {
                labelChoose.Text = "1 Ball";
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            if (labelChoose.Text == "1 Ball")
            {
                labelChoose.Text = "TestMode";
            }
            else
            {
                labelChoose.Text = "1 Ball";
            }
        }

        private void FormHome_MouseClick(object sender, MouseEventArgs e)
        {

            {
                if (labelChoose.Text == "1 Ball")
                {
                    FormName option = new FormName();
                    this.Hide();
                    option.ShowDialog();
                    Close();
                }
                else
                {
                    Formfree option = new Formfree();
                    this.Hide();
                    option.ShowDialog();
                    Close();
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            {
                if (labelChoose.Text == "1 Ball")
                {
                    FormName option = new FormName();
                    this.Hide();
                    option.ShowDialog();
                    Close();
                }
                else
                {
                    Formfree option = new Formfree();
                    this.Hide();
                    option.ShowDialog();
                    Close();
                }
            }
        }

        private void labelChoose_Click(object sender, EventArgs e)
        {
            {
                if (labelChoose.Text == "1 Ball")
                {
                    FormName option = new FormName();
                    this.Hide();
                    option.ShowDialog();
                    Close();
                }
                else
                {
                    Formfree option = new Formfree();
                    this.Hide();
                    option.ShowDialog();
                    Close();
                }
            }
        }

        private void FormHome_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                DialogResult r = MessageBox.Show("Close", "Exit Game?", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (r == DialogResult.Yes)
                {
                    Close();
                }
                else if (r == DialogResult.No)
                {

                }
            }
        }
    }
}
