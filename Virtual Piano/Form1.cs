using System;
using System.Media;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Virtual_Piano
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // 🎵 FIXED: Play sound properly using parameter
        private void PlaySound(string path)
        {
            SoundPlayer player = new SoundPlayer(path);
            player.Play();
        }

        private void MakeTriangle(Button btn)
        {
            GraphicsPath path = new GraphicsPath();

            // Define triangle points
            Point[] points = new Point[]
            {
                new Point(0, 0),
                new Point(btn.Width, btn.Height / 2),
                new Point(0, btn.Height)
            };

            path.AddPolygon(points);

            // Apply shape to button
            btn.Region = new Region(path);
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            MakeTriangle(button1);
        }

        

        // 🎹 Sounds
        private void button1_Click(object sender, EventArgs e) => PlaySound("Sounds/c.wav");
        private void button2_Click(object sender, EventArgs e) => PlaySound("Sounds/c.wav");
        private void button3_Click(object sender, EventArgs e) => PlaySound("Sounds/c.wav");
        private void button4_Click(object sender, EventArgs e) => PlaySound("Sounds/c.wav");
        private void button5_Click(object sender, EventArgs e) => PlaySound("Sounds/D.wav");
        private void button6_Click(object sender, EventArgs e) => PlaySound("Sounds/E.wav");
        private void button7_Click(object sender, EventArgs e) => PlaySound("Sounds/F.wav");
        private void button8_Click(object sender, EventArgs e) => PlaySound("Sounds/F.wav");
        private void button9_Click(object sender, EventArgs e) => PlaySound("Sounds/F.wav");
        private void button10_Click(object sender, EventArgs e) => PlaySound("Sounds/G.wav");
        private void button11_Click(object sender, EventArgs e) => PlaySound("Sounds/A.wav");
        private void button12_Click(object sender, EventArgs e) => PlaySound("Sounds/A.wav");
        private void button13_Click(object sender, EventArgs e) => PlaySound("Sounds/A.wav");
        private void button14_Click(object sender, EventArgs e) => PlaySound("Sounds/A.wav");
        private void button15_Click(object sender, EventArgs e) => PlaySound("Sounds/A.wav");
        private void button16_Click(object sender, EventArgs e) => PlaySound("Sounds/A.wav");
        private void button17_Click(object sender, EventArgs e) => PlaySound("Sounds/A.wav");
        private void button18_Click(object sender, EventArgs e) => PlaySound("Sounds/A.wav");
        private void button19_Click(object sender, EventArgs e) => PlaySound("Sounds/A.wav");
        private void button20_Click(object sender, EventArgs e) => PlaySound("Sounds/A.wav");
        private void button21_Click(object sender, EventArgs e) => PlaySound("Sounds/A.wav");
        private void button22_Click(object sender, EventArgs e) => PlaySound("Sounds/B.wav");
        private void button23_Click(object sender, EventArgs e) => PlaySound("Sounds/C2.wav");

        private void button26_Click(object sender, EventArgs e)
        {

        }
    }
}