using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace practicheskaya14
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            if (this.Tag == null) return;

            int N = (int)this.Tag;

            Graphics g = e.Graphics;

            int centerX = this.Width / 2;
            int centerY = this.Height / 2;

            DrawCircles(g, N, N, 20, centerX, centerY);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int N = Convert.ToInt32(textBox1.Text);

            this.Tag = N; // передаём значение
            this.Invalidate();
        }

        private void DrawCircles(Graphics g, int n, int total, int radius, int centerX, int centerY)
        {
            if (n == 0)
                return;

            double angle = 2 * Math.PI * n / total;

            int x = centerX + (int)(150 * Math.Cos(angle));
            int y = centerY + (int)(150 * Math.Sin(angle));

            g.DrawEllipse(new Pen(Color.Blue, 2),
                x - radius / 2,
                y - radius / 2,
                radius,
                radius);

            radius += 10;

            DrawCircles(g, n - 1, total, radius, centerX, centerY);
        }
    }
}
