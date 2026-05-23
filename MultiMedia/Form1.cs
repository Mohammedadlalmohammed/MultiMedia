using System;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Windows.Forms;
using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using Emgu.CV.Util;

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

        private void channel1_ValueChanged(object sender, EventArgs e)
        {
            if (originalImage == null) return;
            var bar = channel1TrackBar;
            int temp = (bar.Maximum / 2);
            int distance = bar.Value - temp;

            if (currentImageColor == "HSV")
                channel1Offset = (float)(distance * 180.0 / temp);
            else if (currentImageColor == "CMYK")
                channel1Factor = bar.Value / (float)temp;
            else
                channel1Offset = distance * 2.0f;

            ApplyImageFilters();
        }

        private void channel2_ValueChanged(object sender, EventArgs e)
        {
            if (originalImage == null) return;
            var bar = channel2TrackBar;
            int temp = (bar.Maximum / 2);

            if (currentImageColor == "HSV" || currentImageColor == "CMYK")
                channel2Factor = bar.Value / (float)temp;
            else
                channel2Offset = (bar.Value - temp) * 2.0f;

            ApplyImageFilters();
        }

        private void channel3_ValueChanged(object sender, EventArgs e)
        {
            if (originalImage == null) return;
            var bar = channel3TrackBar;
            int temp = (bar.Maximum / 2);

            if (currentImageColor == "HSV" || currentImageColor == "CMYK")
                channel3Factor = bar.Value / (float)temp;
            else
                channel3Offset = (bar.Value - temp) * 2.0f;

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

            Mat bgrProcessed = new Mat();
            CvInvoke.ConvertScaleAbs(originalImage, bgrProcessed, contrastValue, brightnessValue);

            if (currentImageColor == "CMYK")
            {
                Image<Bgr, byte> cmykImage = bgrProcessed.ToImage<Bgr, byte>();
                byte[,,] data = cmykImage.Data;
                int rows = data.GetLength(0);
                int cols = data.GetLength(1);

                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        byte b = data[i, j, 0];
                        byte g = data[i, j, 1];
                        byte r = data[i, j, 2];

                        int c = 255 - r; int m = 255 - g; int y = 255 - b;
                        c = (int)(c * channel1Factor) + (int)channel1Offset;
                        m = (int)(m * channel2Factor) + (int)channel2Offset;
                        y = (int)(y * channel3Factor) + (int)channel3Offset;

                        data[i, j, 2] = (byte)Math.Min(255, Math.Max(0, 255 - c));
                        data[i, j, 1] = (byte)Math.Min(255, Math.Max(0, 255 - m));
                        data[i, j, 0] = (byte)Math.Min(255, Math.Max(0, 255 - y));
                    }
                }
                imageBox1.Image = cmykImage.Mat;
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

                VectorOfMat channels = new VectorOfMat();
                CvInvoke.Split(colorSpaceImage, channels);

                Mat c0 = channels[0];
                Mat c1 = channels[1];
                Mat c2 = channels[2];

                if (currentImageColor == "HSV")
                {
                    using (ScalarArray sa = new ScalarArray(channel1Offset))
                        CvInvoke.Add(c0, sa, c0);

                    using (Mat maskNeg = new Mat()) { CvInvoke.Compare(c0, new ScalarArray(0), maskNeg, CmpType.LessThan); CvInvoke.Add(c0, new ScalarArray(180), c0, maskNeg); }
                    using (Mat maskPos = new Mat()) { CvInvoke.Compare(c0, new ScalarArray(179), maskPos, CmpType.GreaterThan); CvInvoke.Subtract(c0, new ScalarArray(180), c0, maskPos); }

                    CvInvoke.ConvertScaleAbs(c1, c1, channel2Factor, 0);
                    CvInvoke.ConvertScaleAbs(c2, c2, channel3Factor, 0);
                }
                else
                {
                    using (ScalarArray sa0 = new ScalarArray(channel1Offset)) CvInvoke.Add(c0, sa0, c0);
                    using (ScalarArray sa1 = new ScalarArray(channel2Offset)) CvInvoke.Add(c1, sa1, c1);
                    using (ScalarArray sa2 = new ScalarArray(channel3Offset)) CvInvoke.Add(c2, sa2, c2);
                }

                using (VectorOfMat updatedChannels = new VectorOfMat(c0, c1, c2))
                {
                    CvInvoke.Merge(updatedChannels, colorSpaceImage);
                }

                CvInvoke.CvtColor(colorSpaceImage, bgrProcessed, reverseConversion);
            }
            else if (currentImageColor == "RGB")
            {
                VectorOfMat channels = new VectorOfMat();
                CvInvoke.Split(bgrProcessed, channels);

                Mat b = channels[0];
                Mat g = channels[1];
                Mat r = channels[2];

                using (ScalarArray saB = new ScalarArray(channel3Offset)) CvInvoke.Add(b, saB, b);
                using (ScalarArray saG = new ScalarArray(channel2Offset)) CvInvoke.Add(g, saG, g);
                using (ScalarArray saR = new ScalarArray(channel1Offset)) CvInvoke.Add(r, saR, r);

                using (VectorOfMat updatedChannels = new VectorOfMat(b, g, r))
                {
                    CvInvoke.Merge(updatedChannels, bgrProcessed);
                }

            }

            imageBox1.Image = bgrProcessed;
        }

        private void quantizationToolStripMenuItem_DropDownItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            if (originalImage == null) return;


            Mat processedImage = new Mat();
            double divideWith = 255.0 / (int.Parse(e.ClickedItem.Text) - 1);
            MCvScalar colorScalar = new MCvScalar(divideWith, divideWith, divideWith);
            MCvScalar halfColorScalar = new MCvScalar(divideWith / 2, divideWith / 2, divideWith / 2);

            using (ScalarArray sa1 = new ScalarArray(colorScalar)) CvInvoke.Divide(originalImage, sa1, processedImage);
            using (ScalarArray sa2 = new ScalarArray(colorScalar)) CvInvoke.Multiply(processedImage, sa2, processedImage);
            using (ScalarArray sa3 = new ScalarArray(halfColorScalar)) CvInvoke.Add(processedImage, sa3, processedImage);

            imageBox1.Image = processedImage;

            foreach (ToolStripMenuItem item in quantizationToolStripMenuItem.DropDownItems)
            {
                item.Checked = (item.Text == e.ClickedItem.Text);
                item.CheckState = (item.Text == e.ClickedItem.Text) ? CheckState.Checked : CheckState.Unchecked;
            }
        }

        private void ResetSlidersAndVariables()
        {
            channel1Offset = 0f; channel2Offset = 0f; channel3Offset = 0f;
            channel1Factor = 1.0f; channel2Factor = 1.0f; channel3Factor = 1.0f;

            if (channel1TrackBar != null) channel1TrackBar.Value = 100;
            if (channel2TrackBar != null) channel2TrackBar.Value = 100;
            if (channel3TrackBar != null) channel3TrackBar.Value = 100;
        }

        private void Reset_Click(object sender, EventArgs e)
        {
            if (originalImage == null) return;

            ResetSlidersAndVariables();

            brightnessValue = 0;
            contrastValue = 1.0;

            foreach (ToolStripMenuItem item in quantizationToolStripMenuItem.DropDownItems)
            {
                item.Checked = false;
                item.CheckState = CheckState.Unchecked;
            }

            imageBox1.Image = originalImage;
        }
    }
}
