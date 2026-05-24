using System.Drawing;
using Emgu.CV;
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
        private Button _btnImageRgb;
        private Button _btnImageHsv;
        private RgbCubePanel _rgbPanel;
        private Mat _imageForGraph;
        private bool isHSV = false;

        public ColorInfoDialog(Mat imageForGraph = null)
        {
            _imageForGraph = imageForGraph;
            Text = "3D Color Graph";
            Size = new Size(1500, 700);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(30, 30, 30);

            InitializeInfoPanel();
            _rgbPanel = new RgbCubePanel(OnRGBColorPressed, isHSV);

            int targetWidth = (int)(ClientSize.Width * 0.70);
            int targetHeight = ClientSize.Height;

            _rgbPanel.Location = new Point(0, 0);
            _rgbPanel.Size = new Size(targetWidth, targetHeight);
            _rgbPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;

            Controls.Add(_rgbPanel);
            Controls.Add(_infoPanel);
        }

        private void OnRGBColorPressed(RgbCubePanel.Point3D pressedPoint)
        {
            Color selectedColor = pressedPoint.Color;

            int r = selectedColor.R;
            int g = selectedColor.G;
            int b = selectedColor.B;

            _colorPreviewBox.BackColor = selectedColor;

            _lblRgb.Text = $"Red (X):\t{r}\n" +
                           $"Green (Y):\t{g}\n" +
                           $"Blue (Z):\t{b}";

            color_conversion.ColorToHsv(selectedColor, out double h, out double s, out double v);
            _lblHsv.Text = $"Hue:\t\t{h:F0} deg\n" +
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
            int panelLeft = (int)(ClientSize.Width * 0.72);
            int panelWidth = ClientSize.Width - panelLeft - 20;

            _infoPanel = new Panel
            {
                Location = new Point(panelLeft, 20),
                Size = new Size(panelWidth, ClientSize.Height - 40),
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

            _btnRgb = CreateModeButton("RGB", 20, 60);
            _btnRgb.Click += BtnRgb_Click;

            _btnHsv = CreateModeButton("HSV", 120, 60);
            _btnHsv.Click += BtnHsv_Click;

            _btnHsv2D = CreateModeButton("HSV (2D)", 220, 60);
            _btnHsv2D.Click += BtnHsv2D_Click;

            _btnImageRgb = CreateModeButton("Image RGB", 20, 100);
            _btnImageRgb.Click += BtnImageRgb_Click;

            _btnImageHsv = CreateModeButton("Image HSV", 150, 100);
            _btnImageHsv.Click += BtnImageHsv_Click;

            _colorPreviewBox = new Panel
            {
                Location = new Point(20, 150),
                Size = new Size(110, 110),
                BackColor = Color.FromArgb(20, 20, 20),
                BorderStyle = BorderStyle.FixedSingle
            };

            _lblRgb = new Label
            {
                Text = "Red (X):\t--\nGreen (Y):\t--\nBlue (Z):\t--",
                Font = new Font("Segoe UI", 11f, FontStyle.Regular),
                ForeColor = Color.White,
                Location = new Point(20, 280),
                Size = new Size(panelWidth - 40, 75)
            };

            _lblHsv = new Label
            {
                Text = "Hue:\t\t--\nSaturation:\t--\nValue/Bri:\t--",
                Font = new Font("Segoe UI", 11f, FontStyle.Regular),
                ForeColor = Color.LightGray,
                Location = new Point(20, 380),
                Size = new Size(panelWidth - 40, 75)
            };

            _lblCmyk = new Label
            {
                Text = "Cyan:\t\t--\nMagenta:\t--\nYellow:\t\t--\nKey (Black):\t--",
                Font = new Font("Segoe UI", 11f, FontStyle.Regular),
                ForeColor = Color.DarkGray,
                Location = new Point(20, 480),
                Size = new Size(panelWidth - 40, 100)
            };

            _infoPanel.Controls.Add(_lblHeader);
            _infoPanel.Controls.Add(_btnRgb);
            _infoPanel.Controls.Add(_btnHsv);
            _infoPanel.Controls.Add(_btnHsv2D);
            _infoPanel.Controls.Add(_btnImageRgb);
            _infoPanel.Controls.Add(_btnImageHsv);
            _infoPanel.Controls.Add(_colorPreviewBox);
            _infoPanel.Controls.Add(_lblRgb);
            _infoPanel.Controls.Add(_lblHsv);
            _infoPanel.Controls.Add(_lblCmyk);
        }

        private Button CreateModeButton(string text, int x, int y)
        {
            Button button = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(120, 30),
                BackColor = Color.FromArgb(60, 60, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            button.FlatAppearance.BorderSize = 0;
            return button;
        }

        private void BtnRgb_Click(object sender, System.EventArgs e)
        {
            isHSV = false;
            _lblHeader.Text = "RGB SPACE ACTIVE";
            _rgbPanel?.setColorVisualMode(isHSV);
        }

        private void BtnHsv_Click(object sender, System.EventArgs e)
        {
            isHSV = true;
            _lblHeader.Text = "HSV 3D SPACE ACTIVE";
            _rgbPanel?.setColorVisualMode(isHSV);
        }

        private void BtnHsv2D_Click(object sender, System.EventArgs e)
        {
            isHSV = true;
            _lblHeader.Text = "HSV 2D SPACE ACTIVE";
            _rgbPanel?.set2DHSVMode();
        }

        private void BtnImageRgb_Click(object sender, System.EventArgs e)
        {
            if (_imageForGraph == null || _imageForGraph.IsEmpty) return;
            isHSV = false;
            _lblHeader.Text = "IMAGE RGB COLORS";
            _rgbPanel?.setImageColorVisualMode(_imageForGraph, isHSV);
        }

        private void BtnImageHsv_Click(object sender, System.EventArgs e)
        {
            if (_imageForGraph == null || _imageForGraph.IsEmpty) return;
            isHSV = true;
            _lblHeader.Text = "IMAGE HSV COLORS";
            _rgbPanel?.setImageColorVisualMode(_imageForGraph, isHSV);
        }
    }
}
