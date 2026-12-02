using System;
using System.Drawing;
using System.Windows.Forms;

namespace Task1_HouseScene
{
    public partial class Form1 : Form
    {
        bool night = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            // Colours change for Day / Night
            Brush skyBrush;
            Brush grassBrush;
            Brush sunBrush;
            Brush textBrush;
            string text;

            if (night)
            {
                skyBrush = new SolidBrush(Color.MidnightBlue);
                grassBrush = new SolidBrush(Color.DarkGreen);
                sunBrush = new SolidBrush(Color.LightYellow);
                textBrush = new SolidBrush(Color.White);
                text = "Good Night!";
            }
            else
            {
                skyBrush = new SolidBrush(Color.Cyan);
                grassBrush = new SolidBrush(Color.LimeGreen);
                sunBrush = new SolidBrush(Color.Yellow);
                textBrush = new SolidBrush(Color.Black);
                text = "Hello Class!";
            }

            // Sky (rectangle) and grass (rectangle)
            g.FillRectangle(skyBrush, 0, 0, 800, 350);
            g.FillRectangle(grassBrush, 0, 350, 800, 100);

            // Sun / Moon (circle)
            g.FillEllipse(sunBrush, 650, 40, 70, 70);

            // Stars at night (small circles)
            if (night)
            {
                Brush starBrush = new SolidBrush(Color.White);
                g.FillEllipse(starBrush, 100, 50, 10, 10);
                g.FillEllipse(starBrush, 200, 90, 10, 10);
                g.FillEllipse(starBrush, 350, 40, 10, 10);
                g.FillEllipse(starBrush, 500, 80, 10, 10);
            }

            // Clouds in the day (circles)
            if (!night)
            {
                Brush cloudBrush = new SolidBrush(Color.White);
                g.FillEllipse(cloudBrush, 80, 60, 70, 30);
                g.FillEllipse(cloudBrush, 110, 45, 60, 30);
                g.FillEllipse(cloudBrush, 480, 50, 70, 30);
            }

            // Text
            Font font = new Font("Arial", 20);
            g.DrawString(text, font, textBrush, 320, 60);

            // House body (rectangle)
            Brush houseBrush = new SolidBrush(Color.Red);
            g.FillRectangle(houseBrush, 250, 200, 300, 150);

            // Roof (triangle)
            Brush roofBrush = new SolidBrush(Color.Brown);
            Point[] roof = new Point[3];
            roof[0] = new Point(230, 200);
            roof[1] = new Point(400, 130);
            roof[2] = new Point(570, 200);
            g.FillPolygon(roofBrush, roof);

            // Windows (rectangles)
            Brush windowBrush = new SolidBrush(Color.White);
            g.FillRectangle(windowBrush, 270, 240, 70, 50);
            g.FillRectangle(windowBrush, 460, 240, 70, 50);

            // Door (rectangle)
            Brush doorBrush = new SolidBrush(Color.Black);
            g.FillRectangle(doorBrush, 375, 260, 50, 90);

            // Flowers on the grass (small circles)
            Brush flowerBrush = new SolidBrush(Color.White);
            g.FillEllipse(flowerBrush, 100, 380, 15, 15);
            g.FillEllipse(flowerBrush, 650, 380, 15, 15);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            night = !night;

            if (night)
            {
                button1.Text = "Day Mode";
            }
            else
            {
                button1.Text = "Night Mode";
            }

            Invalidate();
        }
    }
}
