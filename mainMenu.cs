using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DinosaurGame
{
    public partial class mainMenu : Form
    {
        public mainMenu()
        {
            InitializeComponent();
        }

        private Label label1;
        private Button btn_play;
        private PictureBox pictureBox1;
        private Button btn_exit;

        private void InitializeComponent()
        {
            ComponentResourceManager resources = new ComponentResourceManager(typeof(mainMenu));
            label1 = new Label();
            btn_play = new Button();
            btn_exit = new Button();
            pictureBox1 = new PictureBox();
            ((ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 47.9999924F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.Location = new Point(196, 111);
            label1.Name = "label1";
            label1.Size = new Size(589, 73);
            label1.TabIndex = 0;
            label1.Text = "DINOSAUR GAME";
            // 
            // btn_play
            // 
            btn_play.Font = new Font("Microsoft Sans Serif", 26.2499962F);
            btn_play.ForeColor = Color.Black;
            btn_play.Location = new Point(387, 227);
            btn_play.Name = "btn_play";
            btn_play.Size = new Size(149, 55);
            btn_play.TabIndex = 1;
            btn_play.Text = "PLAY";
            btn_play.UseVisualStyleBackColor = true;
            btn_play.Click += btn_play_Click;
            // 
            // btn_exit
            // 
            btn_exit.Font = new Font("Microsoft Sans Serif", 26.2499962F);
            btn_exit.Location = new Point(387, 303);
            btn_exit.Name = "btn_exit";
            btn_exit.Size = new Size(149, 55);
            btn_exit.TabIndex = 2;
            btn_exit.Text = "EXIT";
            btn_exit.UseVisualStyleBackColor = true;
            btn_exit.Click += btn_exit_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.ImageLocation = "C:\\Users\\Admin\\Desktop\\kursach\\DinosaurGame\\Images\\MainMenuCrop.png";
            pictureBox1.Location = new Point(-15, 227);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(953, 326);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // mainMenu
            // 
            BackColor = Color.White;
            ClientSize = new Size(904, 532);
            Controls.Add(btn_play);
            Controls.Add(btn_exit);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "mainMenu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dinosaur Game";
            ((ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void btn_play_Click(object sender, EventArgs e)
        {
            Form1 game = new Form1();
            game.Show();
        }
        private void btn_exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
