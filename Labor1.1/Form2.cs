using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Labor1._1
{
    public partial class Form2 : Form
    {
        private System.Windows.Forms.Timer drawTimer;
        private List<Action<Graphics>> shapes = new List<Action<Graphics>>();
        private Random random = new Random();

        private System.Windows.Forms.Timer colorTimer;

        public Form2()
        {
            InitializeComponent();
            drawTimer = new System.Windows.Forms.Timer();
            drawTimer.Interval = 10;
            drawTimer.Tick += DrawTimer_Tick;

            colorTimer = new System.Windows.Forms.Timer();
            colorTimer.Interval = 10;
            colorTimer.Tick += ColorTimer_Tick;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            shapes.Clear();
            drawTimer.Start();
            colorTimer.Start();
        }

        private void DrawTimer_Tick(object sender, EventArgs e)
        {
            // Increase size range for more variety
            int width = random.Next(10, 200);
            int height = random.Next(10, 200);
            int x = random.Next(Math.Max(1, this.ClientSize.Width - width));
            int y = random.Next(Math.Max(1, this.ClientSize.Height - height));
            Rectangle rect = new Rectangle(x, y, width, height);
            Color color = Color.FromArgb(random.Next(256), random.Next(256), random.Next(256));

            int shapeType = random.Next(6); // Now 6 types

            switch (shapeType)
            {
                case 0: // Rectangle
                    shapes.Add(g => g.FillRectangle(new SolidBrush(color), rect));
                    break;
                case 1: // Ellipse
                    shapes.Add(g => g.FillEllipse(new SolidBrush(color), rect));
                    break;
                case 2: // Line
                    Point p1 = new Point(rect.Left, rect.Top);
                    Point p2 = new Point(rect.Right, rect.Bottom);
                    shapes.Add(g => g.DrawLine(new Pen(color, random.Next(1, 10)), p1, p2));
                    break;
                case 3: // Triangle
                    Point t1 = new Point(x + random.Next(width), y + random.Next(height));
                    Point t2 = new Point(x + random.Next(width), y + random.Next(height));
                    Point t3 = new Point(x + random.Next(width), y + random.Next(height));
                    Point[] triangle = new Point[] { t1, t2, t3 };
                    shapes.Add(g => g.FillPolygon(new SolidBrush(color), triangle));
                    break;
                case 4: // Polygon (pentagon)
                    int sides = 5;
                    Point[] pentagon = new Point[sides];
                    double angleStep = 2 * Math.PI / sides;
                    int radius = Math.Min(width, height) / 2;
                    int cx = x + width / 2;
                    int cy = y + height / 2;
                    for (int i = 0; i < sides; i++)
                    {
                        double angle = i * angleStep;
                        pentagon[i] = new Point(
                            cx + (int)(radius * Math.Cos(angle)),
                            cy + (int)(radius * Math.Sin(angle))
                        );
                    }
                    shapes.Add(g => g.FillPolygon(new SolidBrush(color), pentagon));
                    break;
                case 5: // Arc
                    int startAngle = random.Next(0, 360);
                    int sweepAngle = random.Next(10, 270);
                    shapes.Add(g => g.DrawArc(new Pen(color, random.Next(1, 10)), rect, startAngle, sweepAngle));
                    break;
            }

            this.Invalidate();
        }

        private void ColorTimer_Tick(object sender, EventArgs e)
        {
            Color randomColor = Color.FromArgb(
                random.Next(256),
                random.Next(256),
                random.Next(256)
            );
            this.BackColor = randomColor;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            foreach (var drawShape in shapes)
            {
                drawShape(e.Graphics);
            }
        }
    }
}
