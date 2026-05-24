using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using Emgu.CV.Util;
using MaterialSkin.Controls;
using NAudio.Wave;
namespace MultiMedia
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void imageBox1_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                if (files != null && files.Length > 0)
                {
                    string ext = System.IO.Path.GetExtension(files[0]).ToLower();
                    string[] allowedExtensions = { ".bmp", ".dib", ".jpg", ".jpeg", ".jpe", ".jfif", ".gif", ".tif", ".tiff", ".png", ".ico", ".heic", ".hif", ".avif", ".webp" };
                    if (allowedExtensions.Contains(ext))
                    {
                        e.Effect = DragDropEffects.Copy;
                    }
                }
            }
        }
        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                LoadNewImage(openFileDialog1.FileName);
            }
        }
        private void imageBox1_DragDrop(object sender, DragEventArgs e)
        {
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (files != null && files.Length > 0)
            {
                LoadNewImage(files[0]);
            }
        }
        private void LoadNewImage(string path)
        {
            fileName = path;
            originalImage = CvInvoke.Imread(path);
            ResetSlidersAndVariables();
            currentImageColor = "RGB";
            imageBox1.Image = originalImage;
        }
        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (imageBox1.Image == null || string.IsNullOrEmpty(fileName)) return;
            CvInvoke.Imwrite(fileName, imageBox1.Image);
        }
        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (imageBox1.Image == null) return;
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                CvInvoke.Imwrite(saveFileDialog1.FileName, imageBox1.Image);
            }
        }
        private void materialSlider_onValueChanged(object sender, int newValue)
        {
            materialLabel1.Text = materialSlider1.Value.ToString();
            materialLabel2.Text = materialSlider2.Value.ToString();
            materialLabel3.Text = materialSlider3.Value.ToString();
            ApplyImageFilters();
        }
        private void colorToolStripMenuItem_DropDownItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            if (originalImage == null) return;
            ResetSlidersAndVariables();
            switch (e.ClickedItem.Text)
            {
                case "YCbCr": currentImageColor = "YCbCr"; break;
                case "LAB": currentImageColor = "LAB"; break;
                case "YUV": currentImageColor = "YUV"; break;
                case "HSV": currentImageColor = "HSV"; break;
                case "RGB": currentImageColor = "RGB"; break;
                case "CMYK": currentImageColor = "CMYK"; break;
                default: return;
            }
            ApplyImageFilters();
            foreach (ToolStripMenuItem item in colorToolStripMenuItem.DropDownItems)
            {
                item.Checked = (item.Text == e.ClickedItem.Text);
                item.CheckState = (item.Text == e.ClickedItem.Text) ? CheckState.Checked : CheckState.Unchecked;
            }
        }
        private void ApplyImageFilters()
        {
            if (originalImage == null) return;
            if (imageBox1.Image != null && imageBox1.Image != originalImage)
            {
                var oldImg = imageBox1.Image;
                imageBox1.Image = null;
            }
            switch (currentImageColor)
            {
                case "HSV":
                    label1 = "Hue";
                    label2 = "Saturation";
                    label3 = "Value";
                    break;
                case "YCbCr":
                    label1 = "Luminance";
                    label2 = "Chroma Blue";
                    label3 = "Chroma Red";
                    break;
                case "LAB":
                    label1 = "Lightness";
                    label2 = "Green-Red axis";
                    label3 = "Blue-Yellow axis";
                    break;
                case "YUV":
                    label1 = "Luminance";
                    label2 = "Chroma Blue";
                    label3 = "Chroma Red";
                    break;
                case "CMYK":
                    label1 = "Cyan";
                    label2 = "Magenta";
                    label3 = "Yellow";
                    break;
                case "RGB":
                    label1 = "blue";
                    label2 = "green";
                    label3 = "red";
                    break;

            }
            Mat bgrProcessed = new Mat();
            originalImage.CopyTo(bgrProcessed);
            if (currentImageColor == "CMYK")
            {
                Image<Bgr, byte> cmykImage = bgrProcessed.ToImage<Bgr, byte>();
                byte[,,] data = cmykImage.Data;
                int rows = data.GetLength(0);
                int cols = data.GetLength(1);
                CvInvoke.Subtract(new ScalarArray(255), bgrProcessed, bgrProcessed);
                CvInvoke.Add(new ScalarArray(new MCvScalar((materialSlider2.Value - 100) * 3, (materialSlider3.Value - 100) * 3, (materialSlider1.Value - 100) * 3)), bgrProcessed, bgrProcessed);
                CvInvoke.Subtract(new ScalarArray(255), bgrProcessed, bgrProcessed);
                imageBox1.Image = bgrProcessed;
                quantization();
                return;
            }
            ColorConversion targetConversion = ColorConversion.Bgr2Hsv;
            ColorConversion reverseConversion = ColorConversion.Hsv2Bgr;
            bool isCustomSpace = true;
            switch (currentImageColor)
            {
                case "HSV": targetConversion = ColorConversion.Bgr2Hsv; reverseConversion = ColorConversion.Hsv2Bgr; break;
                case "YCbCr": targetConversion = ColorConversion.Bgr2YCrCb; reverseConversion = ColorConversion.YCrCb2Bgr; break;
                case "LAB": targetConversion = ColorConversion.Bgr2Lab; reverseConversion = ColorConversion.Lab2Bgr; break;
                case "YUV": targetConversion = ColorConversion.Bgr2Yuv; reverseConversion = ColorConversion.Yuv2Bgr; break;
                default: isCustomSpace = false; break;
            }
            if (isCustomSpace)
            {
                Mat colorSpaceImage = new Mat();
                CvInvoke.CvtColor(bgrProcessed, colorSpaceImage, targetConversion);
                if (currentImageColor == "HSV")
                {
                    CvInvoke.Add(new ScalarArray(new MCvScalar((materialSlider2.Value - 100) * 3, (materialSlider3.Value - 100) * 3, (materialSlider1.Value - 100) * 3)), colorSpaceImage, colorSpaceImage);
                }
                else
                {
                    CvInvoke.Add(new ScalarArray(new MCvScalar((materialSlider2.Value - 100) * 3, (materialSlider3.Value - 100) * 3, (materialSlider1.Value - 100) * 3)), colorSpaceImage, colorSpaceImage);
                }

                CvInvoke.CvtColor(colorSpaceImage, bgrProcessed, reverseConversion);
            }
            else if (currentImageColor == "RGB")
            {
                CvInvoke.Add(new ScalarArray(new MCvScalar((materialSlider2.Value - 100) * 3, (materialSlider3.Value - 100) * 3, (materialSlider1.Value - 100) * 3)), bgrProcessed, bgrProcessed);
            }
            imageBox1.Image = bgrProcessed;
            quantization();
        }
        private void quantizationToolStripMenuItem_DropDownItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            divideWith = 255.0 / (int.Parse(e.ClickedItem.Text) - 1);
            foreach (ToolStripMenuItem item in quantizationToolStripMenuItem.DropDownItems)
            {
                item.Checked = (item.Text == e.ClickedItem.Text);
                item.CheckState = (item.Text == e.ClickedItem.Text) ? CheckState.Checked : CheckState.Unchecked;
            }
            ApplyImageFilters();
        }
        private void quantization()
        {
            if (originalImage == null) return;
            Mat processedImage = new Mat();
            MCvScalar colorScalar = new MCvScalar(divideWith, divideWith, divideWith);
            MCvScalar halfColorScalar = new MCvScalar(divideWith / 2, divideWith / 2, divideWith / 2);
            using (ScalarArray sa1 = new ScalarArray(colorScalar)) CvInvoke.Divide(imageBox1.Image, sa1, processedImage);
            using (ScalarArray sa2 = new ScalarArray(colorScalar)) CvInvoke.Multiply(processedImage, sa2, processedImage);
            using (ScalarArray sa3 = new ScalarArray(halfColorScalar)) CvInvoke.Add(processedImage, sa3, processedImage);
            imageBox1.Image = processedImage;
        }
        private void ResetSlidersAndVariables()
        {

            if (materialSlider1 != null) materialSlider1.Value = 100;
            if (materialSlider3 != null) materialSlider3.Value = 100;
            if (materialSlider2 != null) materialSlider2.Value = 100;
        }
        private void Reset_Click(object sender, EventArgs e)
        {
            if (originalImage == null) return;
            ResetSlidersAndVariables();
            foreach (ToolStripMenuItem item in quantizationToolStripMenuItem.DropDownItems)
            {
                if (item.Text != "256")
                {
                    item.Checked = false;
                    item.CheckState = CheckState.Unchecked;
                }
                else
                {
                    item.Checked = true;
                    item.CheckState = CheckState.Checked;
                }
            }
            imageBox1.Image = originalImage;
        }

        private void Details_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(fileName) || originalImage == null)
            {
                MessageBox.Show(
                    "No image selected!",
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            FileInfo file = new FileInfo(fileName);

            MessageBox.Show(
                $"Name: {file.Name}\n" +
                $"Extension: {file.Extension}\n" +
                $"Size: {file.Length / 1024.0:F2} KB\n" +
                $"Resolution: {originalImage.Width} x {originalImage.Height}\n" +
                $"Created: {file.CreationTime}\n" +
                $"Modified: {file.LastWriteTime}",
                "Image Details",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void graph_3D_Click(object sender, EventArgs e)
        {
            using (ColorInfoDialog dialog = new ColorInfoDialog())
            {
                dialog.ShowDialog(this);
            }
        }

        private byte clamp(int a)
        {
            return (byte)Math.Min(255, Math.Max(0, a));
        }
    }
}
