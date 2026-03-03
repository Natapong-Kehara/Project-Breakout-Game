namespace Atari_Breakout_Game
{
    partial class Form1Ball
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
            this.components = new System.ComponentModel.Container();
            this.labelScore = new System.Windows.Forms.Label();
            this.labelLife = new System.Windows.Forms.Label();
            this.labelLevel = new System.Windows.Forms.Label();
            this.Player = new System.Windows.Forms.PictureBox();
            this.Ball = new System.Windows.Forms.PictureBox();
            this.GameTimer = new System.Windows.Forms.Timer(this.components);
            this.labelTxt = new System.Windows.Forms.Label();
            this.button_Pause = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.Player)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Ball)).BeginInit();
            this.SuspendLayout();
            // 
            // labelScore
            // 
            this.labelScore.AutoSize = true;
            this.labelScore.Font = new System.Drawing.Font("LomaThin", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelScore.ForeColor = System.Drawing.Color.White;
            this.labelScore.Location = new System.Drawing.Point(371, 9);
            this.labelScore.Name = "labelScore";
            this.labelScore.Size = new System.Drawing.Size(24, 31);
            this.labelScore.TabIndex = 0;
            this.labelScore.Text = "0";
            // 
            // labelLife
            // 
            this.labelLife.AutoSize = true;
            this.labelLife.Font = new System.Drawing.Font("LomaThin", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelLife.ForeColor = System.Drawing.Color.White;
            this.labelLife.Location = new System.Drawing.Point(477, 9);
            this.labelLife.Name = "labelLife";
            this.labelLife.Size = new System.Drawing.Size(24, 31);
            this.labelLife.TabIndex = 1;
            this.labelLife.Text = "3";
            // 
            // labelLevel
            // 
            this.labelLevel.AutoSize = true;
            this.labelLevel.Font = new System.Drawing.Font("LomaThin", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelLevel.ForeColor = System.Drawing.Color.White;
            this.labelLevel.Location = new System.Drawing.Point(569, 9);
            this.labelLevel.Name = "labelLevel";
            this.labelLevel.Size = new System.Drawing.Size(67, 31);
            this.labelLevel.TabIndex = 2;
            this.labelLevel.Text = "Level:1";
            // 
            // Player
            // 
            this.Player.BackColor = System.Drawing.Color.White;
            this.Player.Location = new System.Drawing.Point(450, 620);
            this.Player.Name = "Player";
            this.Player.Size = new System.Drawing.Size(90, 16);
            this.Player.TabIndex = 3;
            this.Player.TabStop = false;
            // 
            // Ball
            // 
            this.Ball.BackColor = System.Drawing.Color.White;
            this.Ball.Location = new System.Drawing.Point(955, 646);
            this.Ball.Name = "Ball";
            this.Ball.Size = new System.Drawing.Size(11, 11);
            this.Ball.TabIndex = 3;
            this.Ball.TabStop = false;
            // 
            // GameTimer
            // 
            this.GameTimer.Interval = 20;
            this.GameTimer.Tick += new System.EventHandler(this.MainGameTimerEvent);
            // 
            // labelTxt
            // 
            this.labelTxt.Font = new System.Drawing.Font("LomaThin", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTxt.ForeColor = System.Drawing.Color.Snow;
            this.labelTxt.Location = new System.Drawing.Point(0, 376);
            this.labelTxt.Name = "labelTxt";
            this.labelTxt.Size = new System.Drawing.Size(965, 59);
            this.labelTxt.TabIndex = 4;
            this.labelTxt.Text = "Click To Start";
            this.labelTxt.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelTxt.Click += new System.EventHandler(this.labelTxt_Click);
            // 
            // button_Pause
            // 
            this.button_Pause.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button_Pause.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.button_Pause.Location = new System.Drawing.Point(888, 5);
            this.button_Pause.Name = "button_Pause";
            this.button_Pause.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.button_Pause.Size = new System.Drawing.Size(66, 47);
            this.button_Pause.TabIndex = 21;
            this.button_Pause.Text = "pause";
            this.button_Pause.UseVisualStyleBackColor = true;
            this.button_Pause.Visible = false;
            // 
            // Form1Ball
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(22)))), ((int)(((byte)(29)))));
            this.ClientSize = new System.Drawing.Size(971, 648);
            this.Controls.Add(this.button_Pause);
            this.Controls.Add(this.labelTxt);
            this.Controls.Add(this.Ball);
            this.Controls.Add(this.Player);
            this.Controls.Add(this.labelLevel);
            this.Controls.Add(this.labelLife);
            this.Controls.Add(this.labelScore);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "Form1Ball";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Brick Breaking";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form1Ball_FormClosed);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Key_Down);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.Key_Up);
            this.MouseClick += new System.Windows.Forms.MouseEventHandler(this.Mouse_Click);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.Game_MouseMove);
            ((System.ComponentModel.ISupportInitialize)(this.Player)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Ball)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelScore;
        private System.Windows.Forms.Label labelLife;
        private System.Windows.Forms.Label labelLevel;
        private System.Windows.Forms.PictureBox Player;
        private System.Windows.Forms.PictureBox Ball;
        private System.Windows.Forms.Timer GameTimer;
        private System.Windows.Forms.Label labelTxt;
        private System.Windows.Forms.Button button_Pause;
    }
}

