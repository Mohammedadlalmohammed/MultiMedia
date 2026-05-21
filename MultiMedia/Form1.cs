using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;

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
            //if (e.Data.GetDataPresent(Type)
            //e.Effect = DragDropEffects.Copy;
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
                originalImage = CvInvoke.Imread(openFileDialog1.FileName);
                imageBox1.Image = originalImage;
            }
        }

        private void imageBox1_DragDrop(object sender, DragEventArgs e)
        {
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (files != null && files.Length > 0)
            {
                originalImage = CvInvoke.Imread(files[0]);
                imageBox1.Image = originalImage;
            }
        }

        private void colorToolStripMenuItem_DropDownItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            if (originalImage == null)
            {
                return;
            }
            Mat newImage = new Mat();
            switch (e.ClickedItem.Text)
            {
                case "YCbCr":
                    CvInvoke.CvtColor(originalImage, newImage, ColorConversion.Bgr2YCrCb);
                    currentImageColor = "YCbCr";
                    break;
                case "LAB":
                    CvInvoke.CvtColor(originalImage, newImage, ColorConversion.Bgr2Lab);
                    currentImageColor = "LAB";
                    break;
                case "YUV":
                    CvInvoke.CvtColor(originalImage, newImage, ColorConversion.Bgr2Yuv);
                    currentImageColor = "YUV";
                    break;
                case "HSV":
                    CvInvoke.CvtColor(originalImage, newImage, ColorConversion.Bgr2Hsv);
                    currentImageColor = "HSV";
                    break;
                case "CMYK":
                    newImage = Bgr2Cmyk();
                    break;
                default: return;
            }
            imageBox1.Image = newImage;
            foreach (ToolStripMenuItem item in colorToolStripMenuItem.DropDownItems)
            {
                if (item.Text != e.ClickedItem.Text)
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
        }
        private Mat Bgr2Cmyk()
        {
            Image<Bgr, byte> newImage = originalImage.ToImage<Bgr, byte>();
            byte[,,] data = newImage.Data;
            for (int i = 0; i < data.GetLength(0); i++)
            {
                for (int j = 0; j < data.GetLength(1); j++)
                {
                    for (int k = 0; k < data.GetLength(2); k++)
                    {
                        data[i, j, k] = (byte)(255 - data[i, j, k]);
                    }
                }
            }
            return newImage.Mat;
        }

        private void contrast()
        {

        }

        private void brightness1_ValueChanged(object sender, EventArgs e)
        {
            int temp = (brightness1.Maximum / 2);
            int brightness = (int)((brightness1.Value - temp) * 200.0 / temp);
            Mat newImage = new Mat();
            CvInvoke.Add(originalImage, new ScalarArray(brightness), newImage);
            imageBox1.Image = newImage;
        }

        private void contrast1_ValueChanged(object sender, EventArgs e)
        {
            int temp = (contrast1.Maximum / 2);
            int value = (contrast1.Value - temp);
            float contrast;
            if (value <= 0)
            {
                contrast = contrast1.Value / (float)temp;
            }
            else
            {
                contrast = (float)((value * 7.0 + temp) / temp);
            }
            Mat newImage = new Mat();
            CvInvoke.Multiply(originalImage, new ScalarArray(contrast), newImage);
            imageBox1.Image = newImage;
        }
        private void red_ValueChanged(object sender, EventArgs e)
        {
            int temp = (red1.Maximum / 2);
            int value = (red1.Value - temp);
            float red;
            if (value <= 0)
            {
                red = red1.Value / (float)temp;
            }
            else
            {
                red = (float)((value * 7.0 + temp) / temp);
            }
            Mat newImage = new Mat();
            CvInvoke.Multiply(originalImage, new ScalarArray(new MCvScalar(1, 1, red)), newImage);
            imageBox1.Image = newImage;
        }
        private void blue_ValueChanged(object sender, EventArgs e)
        {
            int temp = (blue1.Maximum / 2);
            int value = (blue1.Value - temp);
            float blue;
            if (value <= 0)
            {
                blue = blue1.Value / (float)temp;
            }
            else
            {
                blue = (float)((value * 7.0 + temp) / temp);
            }
            Mat newImage = new Mat();
            CvInvoke.Multiply(originalImage, new ScalarArray(new MCvScalar(blue, 1, 1)), newImage);
            imageBox1.Image = newImage;
        }
        private void green_ValueChanged(object sender, EventArgs e)
        {
            int temp = (green1.Maximum / 2);
            int value = (green1.Value - temp);
            float green;
            if (value <= 0)
            {
                green = green1.Value / (float)temp;
            }
            else
            {
                green = (float)((value * 7.0 + temp) / temp);
            }
            Mat newImage = new Mat();
            CvInvoke.Multiply(originalImage, new ScalarArray(new MCvScalar(1, green, 1)), newImage);
            imageBox1.Image = newImage;
        }
    }
}
