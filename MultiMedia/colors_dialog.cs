using System;
using System.Drawing;
using System.Windows.Forms;

namespace MultiMedia
{
    public class ColorInfoDialog : Form
    {
        private Panel _infoPanel;
        private Panel _colorPreviewBox;
        private Label _lblHeader;
        private Label _lblRgb;
        private Label _lblHsv;
        private Label _lblCmyk;
        private Button _btnRgb;
        private Button _btnHsv;
        private Button _btnHsv2D;
        private RgbCubePanel _rgbPanel;
        private bool isHSV = false;

        public ColorInfoDialog()
        {
            this.Text = "3D Color Graph";
            this.Size = new Size(1500, 700);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(30, 30, 30);

            InitializeInfoPanel();
            Action<RgbCubePanel.Point3D> pressFunction  = OnRGBColorPressed;

            _rgbPanel = new RgbCubePanel(pressFunction, isHSV);

            int targetWidth = (int)(this.ClientSize.Width * 0.70);
            int targetHeight = this.ClientSize.Height;

            _rgbPanel.Location = new Point(0, 0);
            _rgbPanel.Size = new Size(targetWidth, targetHeight);
            _rgbPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;

            this.Controls.Add(_rgbPanel);
            this.Controls.Add(_infoPanel);
        }

        private void OnRGBColorPressed(RgbCubePanel.Point3D pressedPoint)
        {
            
            Color selectedColor = pressedPoint.Color;

            int r = (int)selectedColor.R;
            int g = (int)selectedColor.G;
            int b = (int)selectedColor.B;

            _colorPreviewBox.BackColor = selectedColor;

            _lblRgb.Text = $"Red (X):\t{r}\n" +
                           $"Green (Y):\t{g}\n" +
                           $"Blue (Z):\t{b}";

            color_conversion.ColorToHsv(selectedColor, out double h, out double s, out double v);
            _lblHsv.Text = $"Hue:\t\t{h:F0}°\n" +
                           $"Saturation:\t{(s * 100):F0}%\n" +
                           $"Value/Bri:\t{(v * 100):F0}%";

            color_conversion.ColorToCmyk(r, g, b, out double c, out double m, out double y, out double k);
            _lblCmyk.Text = $"Cyan:\t\t{(c * 100):F0}%\n" +
                            $"Magenta:\t{(m * 100):F0}%\n" +
                            $"Yellow:\t\t{(y * 100):F0}%\n" +
                            $"Key (Black):\t{(k * 100):F0}%";
        }

        private void InitializeInfoPanel()
        {
            int panelLeft = (int)(this.ClientSize.Width * 0.72);
            int panelWidth = this.ClientSize.Width - panelLeft - 20;

            _infoPanel = new Panel
            {
                Location = new Point(panelLeft, 20),
                Size = new Size(panelWidth, this.ClientSize.Height - 40),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right,
                BackColor = Color.FromArgb(40, 40, 40)
            };

            _lblHeader = new Label
            {
                Text = "SELECTED COLOR",
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = Color.Gold,
                Location = new Point(20, 20),
                Size = new Size(panelWidth - 40, 30)
            };

            _btnRgb = new Button
            {
                Text = "RGB",
                Location = new Point(20, 60),
                Size = new Size(90, 30),
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            _btnRgb.FlatAppearance.BorderSize = 0;
            _btnRgb.Click += BtnRgb_Click;

            _btnHsv = new Button
            {
                Text = "HSV",
                Location = new Point(120, 60),
                Size = new Size(90, 30),
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            _btnHsv.FlatAppearance.BorderSize = 0;
            _btnHsv.Click += BtnHsv_Click;

            _btnHsv2D = new Button
            {
                Text = "HSV (2D)",
                Location = new Point(220, 60),
                Size = new Size(90, 30),
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            _btnHsv2D.FlatAppearance.BorderSize = 0;
            _btnHsv2D.Click += BtnHsv2D_Click;

            _colorPreviewBox = new Panel
            {
                Location = new Point(20, 110),
                Size = new Size(110, 110),
                BackColor = Color.FromArgb(20, 20, 20),
                BorderStyle = BorderStyle.FixedSingle
            };

            _lblRgb = new Label
            {
                Text = "Red (X):\t--\nGreen (Y):\t--\nBlue (Z):\t--",
                Font = new Font("Segoe UI", 11f, FontStyle.Regular),
                ForeColor = Color.White,
                Location = new Point(20, 240),
                Size = new Size(panelWidth - 40, 75)
            };

            _lblHsv = new Label
            {
                Text = "Hue:\t\t--\nSaturation:\t--\nValue/Bri:\t--",
                Font = new Font("Segoe UI", 11f, FontStyle.Regular),
                ForeColor = Color.LightGray,
                Location = new Point(20, 340),
                Size = new Size(panelWidth - 40, 75)
            };

            _lblCmyk = new Label
            {
                Text = "Cyan:\t\t--\nMagenta:\t--\nYellow:\t\t--\nKey (Black):\t--",
                Font = new Font("Segoe UI", 11f, FontStyle.Regular),
                ForeColor = Color.DarkGray,
                Location = new Point(20, 440),
                Size = new Size(panelWidth - 40, 100)
            };

            _infoPanel.Controls.Add(_lblHeader);
            _infoPanel.Controls.Add(_btnRgb);
            _infoPanel.Controls.Add(_btnHsv);
            _infoPanel.Controls.Add(_btnHsv2D);
            _infoPanel.Controls.Add(_colorPreviewBox);
            _infoPanel.Controls.Add(_lblRgb);
            _infoPanel.Controls.Add(_lblHsv);
            _infoPanel.Controls.Add(_lblCmyk);
        }

        private void BtnRgb_Click(object sender, EventArgs e)
        {
            isHSV = false;
            _lblHeader.Text = "RGB SPACE ACTIVE";
            if (_rgbPanel != null)
            {
                _rgbPanel.setColorVisualMode(isHSV);
            }
        }

        private void BtnHsv_Click(object sender, EventArgs e)
        {
            isHSV = true;
            _lblHeader.Text = "HSV 3D SPACE ACTIVE";
            if (_rgbPanel != null)
            {
                _rgbPanel.setColorVisualMode(isHSV);
            }
        }

        private void BtnHsv2D_Click(object sender, EventArgs e)
        {
            isHSV = true;
            _lblHeader.Text = "HSV 2D SPACE ACTIVE";
            if (_rgbPanel != null)
            {
                _rgbPanel.set2DHSVMode();
            }
        }

        
    }
}