namespace Atari_Breakout_Game
{
    partial class FormHome
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.RightButton = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.labelChoose = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RightButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("LomaThin", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(0, 415);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(973, 102);
            this.label1.TabIndex = 0;
            this.label1.Text = "Click to Start";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::Atari_Breakout_Game.Properties.Resources._3669295_ic_white_filled_play_circle_icon02;
            this.pictureBox2.Location = new System.Drawing.Point(196, 536);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(64, 69);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pictureBox2.TabIndex = 3;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Click += new System.EventHandler(this.pictureBox2_Click);
            // 
            // RightButton
            // 
            this.RightButton.Image = global::Atari_Breakout_Game.Properties.Resources._3669295_ic_white_filled_play_circle_icon;
            this.RightButton.Location = new System.Drawing.Point(705, 536);
            this.RightButton.Name = "RightButton";
            this.RightButton.Size = new System.Drawing.Size(64, 69);
            this.RightButton.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.RightButton.TabIndex = 2;
            this.RightButton.TabStop = false;
            this.RightButton.Click += new System.EventHandler(this.RightButton_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Atari_Breakout_Game.Properties.Resources._0001;
            this.pictureBox1.InitialImage = null;
            this.pictureBox1.Location = new System.Drawing.Point(207, 252);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(562, 149);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // labelChoose
            // 
            this.labelChoose.Font = new System.Drawing.Font("LomaThin", 48F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelChoose.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.labelChoose.Location = new System.Drawing.Point(266, 517);
            this.labelChoose.Name = "labelChoose";
            this.labelChoose.Size = new System.Drawing.Size(433, 122);
            this.labelChoose.TabIndex = 4;
            this.labelChoose.Text = "1 Ball";
            this.labelChoose.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelChoose.Click += new System.EventHandler(this.labelChoose_Click);
            // 
            // FormHome
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(22)))), ((int)(((byte)(29)))));
            this.ClientSize = new System.Drawing.Size(971, 648);
            this.Controls.Add(this.labelChoose);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.RightButton);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.Name = "FormHome";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Brick Breaking";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormHome_KeyDown);
            this.MouseClick += new System.Windows.Forms.MouseEventHandler(this.FormHome_MouseClick);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RightButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox RightButton;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label labelChoose;
    }
}