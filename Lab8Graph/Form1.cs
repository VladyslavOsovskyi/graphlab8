using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
namespace Lab8Graph
{

    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }
        private PointF[] GetPoints()
        {
            try
            {
                PointF[] pts = new PointF[4];
                pts[0] = new PointF(float.Parse(textBox1.Text), float.Parse(textBox2.Text));
                pts[1] = new PointF(float.Parse(textBox3.Text), float.Parse(textBox4.Text));
                pts[2] = new PointF(float.Parse(textBox5.Text), float.Parse(textBox6.Text));
                pts[3] = new PointF(float.Parse(textBox7.Text), float.Parse(textBox8.Text));
                return pts;
            }
            catch
            {
                MessageBox.Show("Ѕудь ласка, введ≥ть коректн≥ числа у вс≥ 8 пол≥в.");
                return null;
            }
        }
        private void DrawPoints(Graphics g, PointF[] pts)
        {
            for (int i = 0; i < pts.Length; i++)
            {
                g.FillEllipse(Brushes.Red, pts[i].X - 4, pts[i].Y - 4, 8, 8);
                g.DrawString("P" + (i + 1), new Font("Arial", 10), Brushes.Black, pts[i].X + 5, pts[i].Y + 5);
            }
        }

        private void btnBeze_Click(object sender, EventArgs e)
        {
            PointF[] p = GetPoints();
            if (p == null) return;

            Bitmap bmp = new Bitmap(picBox.Width, picBox.Height);
            Graphics g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            Pen dashedPen = new Pen(Color.Gray, 1) { DashStyle = DashStyle.Dash };
            g.DrawLine(dashedPen, p[0], p[1]);
            g.DrawLine(dashedPen, p[1], p[2]);
            g.DrawLine(dashedPen, p[2], p[3]);

            Pen curvePen = new Pen(Color.Blue, 3);
            g.DrawBezier(curvePen, p[0], p[1], p[2], p[3]);

            DrawPoints(g, p);

            picBox.Image = bmp;
        }

        private void btnErmit_Click(object sender, EventArgs e)
        {
            PointF[] p = GetPoints();
            if (p == null) return;

            Bitmap bmp = new Bitmap(picBox.Width, picBox.Height);
            Graphics g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            Pen arrowPen = new Pen(Color.Green, 2) { CustomEndCap = new AdjustableArrowCap(4, 4) };
            g.DrawLine(arrowPen, p[0], p[1]);
            g.DrawLine(arrowPen, p[3], p[2]);

            float R1x = 3 * (p[1].X - p[0].X);
            float R1y = 3 * (p[1].Y - p[0].Y);
            float R4x = 3 * (p[3].X - p[2].X);
            float R4y = 3 * (p[3].Y - p[2].Y);

            Pen curvePen = new Pen(Color.Magenta, 3);
            PointF prevPoint = p[0];

            for (float t = 0.02f; t <= 1.0f; t += 0.02f)
            {

                float h1 = 2 * t * t * t - 3 * t * t + 1;
                float h2 = -2 * t * t * t + 3 * t * t;
                float h3 = t * t * t - 2 * t * t + t;
                float h4 = t * t * t - t * t;

                float xt = p[0].X * h1 + p[3].X * h2 + R1x * h3 + R4x * h4;
                float yt = p[0].Y * h1 + p[3].Y * h2 + R1y * h3 + R4y * h4;

                PointF currentPoint = new PointF(xt, yt);

                g.DrawLine(curvePen, prevPoint, currentPoint);
                prevPoint = currentPoint;
            }

            DrawPoints(g, p);

            picBox.Image = bmp;
        }
    }
}
