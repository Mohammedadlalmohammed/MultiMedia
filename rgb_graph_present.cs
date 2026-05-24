using System;
using System.Drawing;
using System.Windows.Forms;

namespace MultiMedia
{
    public class RgbCubePanel : Panel
    {
        private Timer timer;

        private float angleY = 0;

        // Example selected color
        public Color SelectedColor = Color.MediumPurple;

        public RgbCubePanel()
        {
            DoubleBuffered = true;
            BackColor = Color.White;

            timer = new Timer();
            timer.Interval = 30;
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            angleY += 0.02f;

            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;

            g.SmoothingMode =
                System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            DrawRgbCube(g);
        }

        private void DrawRgbCube(Graphics g)
        {
            Point3D[] cube =
            {
                new Point3D(0,0,0),
                new Point3D(255,0,0),
                new Point3D(255,255,0),
                new Point3D(0,255,0),

                new Point3D(0,0,255),
                new Point3D(255,0,255),
                new Point3D(255,255,255),
                new Point3D(0,255,255),
            };

            PointF[] projected = new PointF[cube.Length];

            for (int i = 0; i < cube.Length; i++)
            {
                Point3D rotated = RotateY(cube[i], angleY);

                projected[i] = Project(rotated);
            }

            Pen pen = new Pen(Color.Black, 2);

            // Front square
            DrawEdge(g, pen, projected, 0, 1);
            DrawEdge(g, pen, projected, 1, 2);
            DrawEdge(g, pen, projected, 2, 3);
            DrawEdge(g, pen, projected, 3, 0);

            // Back square
            DrawEdge(g, pen, projected, 4, 5);
            DrawEdge(g, pen, projected, 5, 6);
            DrawEdge(g, pen, projected, 6, 7);
            DrawEdge(g, pen, projected, 7, 4);

            // Connections
            DrawEdge(g, pen, projected, 0, 4);
            DrawEdge(g, pen, projected, 1, 5);
            DrawEdge(g, pen, projected, 2, 6);
            DrawEdge(g, pen, projected, 3, 7);

            DrawAxisLabels(g);

            DrawSelectedColorPoint(g);
        }

        private void DrawSelectedColorPoint(Graphics g)
        {
            Point3D p3d = new Point3D(
                SelectedColor.R,
                SelectedColor.G,
                SelectedColor.B
            );

            Point3D rotated = RotateY(p3d, angleY);

            PointF p2d = Project(rotated);

            using (Brush brush = new SolidBrush(SelectedColor))
            {
                g.FillEllipse(
                    brush,
                    p2d.X - 6,
                    p2d.Y - 6,
                    12,
                    12
                );
            }

            g.DrawEllipse(
                Pens.Black,
                p2d.X - 6,
                p2d.Y - 6,
                12,
                12
            );
        }

        private void DrawAxisLabels(Graphics g)
        {
            Font font = new Font("Arial", 10, FontStyle.Bold);

            g.DrawString("R", font, Brushes.Red, 260, 320);
            g.DrawString("G", font, Brushes.Green, 420, 320);
            g.DrawString("B", font, Brushes.Blue, 340, 120);
        }

        private void DrawEdge(
            Graphics g,
            Pen pen,
            PointF[] pts,
            int a,
            int b)
        {
            g.DrawLine(pen, pts[a], pts[b]);
        }

        private Point3D RotateY(Point3D p, float angle)
        {
            float centeredX = p.X - 128;
            float centeredZ = p.Z - 128;

            float cos = (float)Math.Cos(angle);
            float sin = (float)Math.Sin(angle);

            float x = centeredX * cos - centeredZ * sin;
            float z = centeredX * sin + centeredZ * cos;

            return new Point3D(
                x,
                p.Y - 128,
                z
            );
        }

        private PointF Project(Point3D p)
        {
            float distance = 400;

            float scale =
                distance / (distance + p.Z + 200);

            float x = p.X * scale;
            float y = p.Y * scale;

            return new PointF(
                x + Width / 2,
                Height / 2 - y
            );
        }
    }

    public class Point3D
    {
        public float X;
        public float Y;
        public float Z;

        public Point3D(float x, float y, float z)
        {
            X = x;
            Y = y;
            Z = z;
        }
    }
}