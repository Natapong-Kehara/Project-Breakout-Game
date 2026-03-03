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
    public partial class FormName : Form
    {
        public FormName()
        {
            InitializeComponent();
        }


        private void label2_Click(object sender, EventArgs e)
        {
            string playerI = textBoxName.Text;
            if (playerI != "")
            {
                Form1Ball option = new Form1Ball();
                option.player = playerI;
                this.Hide();
                option.ShowDialog();
                this.Close();
            }
            else
            {
                DialogResult r = MessageBox.Show("กรุณาใส่ชื่อ", "ใส่ชื่อ", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (r == DialogResult.Yes)
                {

                }
                else
                {
                    Close();
                }
            }
        }

        private void FormName_MouseClick(object sender, MouseEventArgs e)
        {
            string playerI = textBoxName.Text;
            if (playerI != "")
            {
                Form1Ball option = new Form1Ball();
                option.player = playerI;
                this.Hide();
                option.ShowDialog();
                this.Close();
            }
            else
            {
                DialogResult r = MessageBox.Show("กรุณาใส่ชื่อ", "ใส่ชื่อ", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (r == DialogResult.Yes)
                {

                }
                else
                {
                    Close();
                }
            }
        }

        private void FormName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string playerI = textBoxName.Text;
                if (playerI != "")
                {
                    Form1Ball option = new Form1Ball();
                    option.player = playerI;
                    this.Hide();
                    option.ShowDialog();
                    this.Close();
                }
                else
                {
                    DialogResult r = MessageBox.Show("กรุณาใส่ชื่อ", "ใส่ชื่อ", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (r == DialogResult.Yes)
                    {

                    }
                    else
                    {
                        Close();
                    }
                }
            }
            else if (e.KeyCode == Keys.Escape)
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

        private void textBoxName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string playerI = textBoxName.Text;
                if (playerI != "")
                {
                    Form1Ball option = new Form1Ball();
                    option.player = playerI;
                    this.Hide();
                    option.ShowDialog();
                    this.Close();
                }
                else
                {
                    DialogResult r = MessageBox.Show("กรุณาใส่ชื่อ", "ใส่ชื่อ", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (r == DialogResult.Yes)
                    {

                    }
                    else
                    {
                        Close();
                    }
                }
            }
            else if (e.KeyCode == Keys.Escape)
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
