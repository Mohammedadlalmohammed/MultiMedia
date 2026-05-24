using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Emgu.CV;
using Emgu.CV.Structure;

namespace MultiMedia
{
    public class RgbCubePanel : UserControl
    {
        private const int MaxImageGraphPoints = 6000;
        private List<Point3D> _pixelPoints = new List<Point3D>();
        private double viewAngleX = 45;
        private double viewAngleY = -45;
        private bool is2DHSV = false;

        private Point _lastMousePos;
        private bool _isDragging = false;

        private float _zoomFactor = 1.2f;
        private const float MinZoom = 0.3f;
        private const float MaxZoom = 5.0f;

        private Action<Point3D> _onColorPressed;

        public struct Point3D
        {
            public double X, Y, Z;
            public Color Color;

            public Point3D(double x, double y, double z, Color color)
            {
                X = x;
                Y = y;
                Z = z;
                Color = color;
            }
        }

        public RgbCubePanel(Action<Point3D> onColorPressed, bool isHSV = false)
        {
            _onColorPressed = onColorPressed;

            DoubleBuffered = true;
            BackColor = Color.Black;

            MouseDown += RgbCubePanel_MouseDown;
            MouseMove += RgbCubePanel_MouseMove;
            MouseUp += RgbCubePanel_MouseUp;
            MouseWheel += RgbCubePanel_MouseWheel;

            handleCreateColors(isHSV);
        }

        public void set2DHSVMode()
        {
            is2DHSV = true;
            Create2DHSVPoints();
            Invalidate();
        }

        public void setColorVisualMode(bool isHSV)
        {
            is2DHSV = false;
            handleCreateColors(isHSV);
            Invalidate();
        }

        public void setImageColorVisualMode(Mat image, bool isHSV)
        {
            if (image == null || image.IsEmpty) return;

            is2DHSV = false;
            if (isHSV)
            {
                CreateImageHSVPoints(image);
            }
            else
            {
                CreateImageRGBPoints(image);
            }
            Invalidate();
        }

        private void handleCreateColors(bool isHSV)
        {
            if (isHSV)
            {
                CreateHSVPoints();
            }
            else
            {
                createColorPoints();
            }
        }

        private void createColorPoints()
        {
            _pixelPoints.Clear();
            double step = 255.0 / 4;

            for (int r = 0; r < 5; r++)
            {
                double rVal = r * step;
                for (int g = 0; g < 5; g++)
                {
                    double gVal = g * step;
                    for (int b = 0; b < 5; b++)
                    {
                        double bVal = b * step;
                        Color dotColor = Color.FromArgb((int)rVal, (int)gVal, (int)bVal);
                        _pixelPoints.Add(new Point3D(rVal, gVal, bVal, dotColor));
                    }
                }
            }
        }

        private void CreateImageRGBPoints(Mat image)
        {
            _pixelPoints.Clear();
            using Image<Bgr, byte> imageData = image.ToImage<Bgr, byte>();
            byte[,,] data = imageData.Data;

            int rows = data.GetLength(0);
            int cols = data.GetLength(1);
            int stride = GetImageSampleStride(rows, cols);

            for (int y = 0; y < rows; y += stride)
            {
                for (int x = 0; x < cols; x += stride)
                {
                    byte b = data[y, x, 0];
                    byte g = data[y, x, 1];
                    byte r = data[y, x, 2];
                    Color color = Color.FromArgb(r, g, b);
                    _pixelPoints.Add(new Point3D(r, g, b, color));
                }
            }
        }

        private void CreateImageHSVPoints(Mat image)
        {
            _pixelPoints.Clear();
            using Image<Bgr, byte> imageData = image.ToImage<Bgr, byte>();
            byte[,,] data = imageData.Data;

            int rows = data.GetLength(0);
            int cols = data.GetLength(1);
            int stride = GetImageSampleStride(rows, cols);
            double maxRadius = 127.5;

            for (int y = 0; y < rows; y += stride)
            {
                for (int x = 0; x < cols; x += stride)
                {
                    byte b = data[y, x, 0];
                    byte g = data[y, x, 1];
                    byte r = data[y, x, 2];
                    Color color = Color.FromArgb(r, g, b);

                    color_conversion.ColorToHsv(color, out double hue, out double saturation, out double value);
                    double radians = hue * Math.PI / 180.0;
                    double radius = saturation * maxRadius;
                    double pointX = 127.5 + radius * Math.Cos(radians);
                    double pointZ = 127.5 + radius * Math.Sin(radians);
                    double pointY = value * 255.0;

                    _pixelPoints.Add(new Point3D(pointX, pointY, pointZ, color));
                }
            }
        }

        private int GetImageSampleStride(int rows, int cols)
        {
            int totalPixels = Math.Max(1, rows * cols);
            return Math.Max(1, (int)Math.Ceiling(Math.Sqrt(totalPixels / (double)MaxImageGraphPoints)));
        }

        private void Create2DHSVPoints()
        {
            _pixelPoints.Clear();

            int hueSteps = 360;
            int satSteps = 100;
            double maxRadius = 180;

            for (int h = 0; h < hueSteps; h++)
            {
                double hue = (360.0 / hueSteps) * h;

                for (int s = 0; s < satSteps; s++)
                {
                    double saturation = (1.0 / (satSteps - 1)) * s;
                    double radians = hue * Math.PI / 180.0;
                    double radius = saturation * maxRadius;
                    double x = maxRadius + radius * Math.Cos(radians);
                    double y = maxRadius + radius * Math.Sin(radians);
                    Color color = color_conversion.HSVtoRGB(hue, saturation, 1.0);

                    _pixelPoints.Add(new Point3D(x, y, 0, color));
                }
            }
        }

        private void CreateHSVPoints()
        {
            _pixelPoints.Clear();

            int hueSteps = 12;
            int satSteps = 5;
            int valSteps = 5;
            double maxRadius = 127.5;

            for (int h = 0; h < hueSteps; h++)
            {
                double hue = (360.0 / hueSteps) * h;

                for (int s = 0; s < satSteps; s++)
                {
                    double saturation = (1.0 / (satSteps - 1)) * s;

                    for (int v = 0; v < valSteps; v++)
                    {
                        double value = (1.0 / (valSteps - 1)) * v;
                        double radians = hue * Math.PI / 180.0;
                        double radius = saturation * maxRadius;
                        double x = 127.5 + radius * Math.Cos(radians);
                        double z = 127.5 + radius * Math.Sin(radians);
                        double y = value * 255.0;
                        Color color = color_conversion.HSVtoRGB(hue, saturation, value);

                        _pixelPoints.Add(new Point3D(x, y, z, color));
                    }
                }
            }
        }

        private void RgbCubePanel_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;

            int sphereRadius = 4;
            bool pointClicked = false;

            foreach (var pt in _pixelPoints)
            {
                PointF screenPos = Project3DTo2D(pt.X, pt.Y, pt.Z);
                double distance = Math.Sqrt(Math.Pow(e.X - screenPos.X, 2) + Math.Pow(e.Y - screenPos.Y, 2));

                if (distance <= sphereRadius)
                {
                    pointClicked = true;
                    _onColorPressed?.Invoke(pt);
                    break;
                }
            }

            if (!pointClicked)
            {
                _isDragging = true;
                _lastMousePos = e.Location;
            }
        }

        private void RgbCubePanel_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_isDragging) return;

            double deltaX = e.X - _lastMousePos.X;
            double deltaY = e.Y - _lastMousePos.Y;

            viewAngleY += deltaX * 0.5;
            viewAngleX += deltaY * 0.5;

            _lastMousePos = e.Location;
            Invalidate();
        }

        private void RgbCubePanel_MouseUp(object sender, MouseEventArgs e)
        {
            _isDragging = false;
        }

        private void RgbCubePanel_MouseWheel(object sender, MouseEventArgs e)
        {
            _zoomFactor += e.Delta > 0 ? 0.1f : -0.1f;

            if (_zoomFactor < MinZoom) _zoomFactor = MinZoom;
            if (_zoomFactor > MaxZoom) _zoomFactor = MaxZoom;

            Invalidate();
        }

        private PointF Project3DTo2D(double x3d, double y3d, double z3d)
        {
            int centerX = Width / 2;
            int centerY = Height / 2;

            double localX = x3d - 127.5;
            double localY = y3d - 127.5;
            double localZ = z3d - 127.5;

            double radX = viewAngleX * Math.PI / 180.0;
            double radY = viewAngleY * Math.PI / 180.0;

            double rotatedX = localX * Math.Cos(radY) - localZ * Math.Sin(radY);
            double rotatedZ = localX * Math.Sin(radY) + localZ * Math.Cos(radY);
            double rotatedY = localY * Math.Cos(radX) - rotatedZ * Math.Sin(radX);

            float screenX = (float)(centerX + rotatedX * _zoomFactor);
            float screenY = (float)(centerY - rotatedY * _zoomFactor);

            return new PointF(screenX, screenY);
        }

        private void onPaint2D(Graphics g)
        {
            using (SolidBrush brush = new SolidBrush(Color.Black))
            {
                foreach (var pt in _pixelPoints)
                {
                    PointF screenPosition = Project3DTo2D(pt.X, pt.Y, pt.Z);
                    brush.Color = pt.Color;
                    g.FillRectangle(brush, screenPosition.X, screenPosition.Y, 2, 2);
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            if (is2DHSV)
            {
                onPaint2D(g);
                return;
            }

            int sphereRadius = _pixelPoints.Count > 1000 ? 2 : 4;
            int diameter = sphereRadius * 2;

            foreach (var pt in _pixelPoints)
            {
                PointF screenPosition = Project3DTo2D(pt.X, pt.Y, pt.Z);

                RectangleF sphereBounds = new RectangleF(
                    screenPosition.X - sphereRadius,
                    screenPosition.Y - sphereRadius,
                    diameter,
                    diameter
                );

                using (SolidBrush brush = new SolidBrush(pt.Color))
                {
                    g.FillEllipse(brush, sphereBounds);
                }
            }
        }
    }
}
