using System.Windows.Forms;
using System.Drawing;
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
                String path = openFileDialog1.FileName;
                if (path != null) { setImage(path); }
            }
        }

        private void imageBox1_DragDrop(object sender, DragEventArgs e)
        {
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (files != null && files.Length > 0)
            {
                String path = files[0];
                setImage(path);
            }
        }

        private void setImage(String path)
        {
            fileName = path;
            originalImage = CvInvoke.Imread(path);
            currentImage = originalImage.Clone();
            imageBox1.Image = currentImage;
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
                case "RGB":
                    originalImage.CopyTo(newImage);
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
            //Mat newImage = new Mat();
            //CvInvoke.Add(originalImage, new ScalarArray(brightness), newImage);
            //imageBox1.Image = newImage;
            brightnessScalarArray = new ScalarArray(brightness);
            temp11();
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
            //Mat newImage = new Mat();
            //CvInvoke.Multiply(originalImage, new ScalarArray(contrast), newImage);
            //imageBox1.Image = newImage;
            contrastScalarArray = new ScalarArray(contrast);
            temp11();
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
            //Mat newImage = new Mat();
            //CvInvoke.Multiply(originalImage, new ScalarArray(new MCvScalar(1, 1, red)), newImage);
            redScalarArray = new ScalarArray(new MCvScalar(1, 1, red));
            temp11();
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
            //Mat newImage = new Mat();
            //CvInvoke.Multiply(originalImage, new ScalarArray(new MCvScalar(blue, 1, 1)), newImage);
            //imageBox1.Image = newImage;
            blueScalarArray = new ScalarArray(new MCvScalar(blue, 1, 1));
            temp11();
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
            //Mat newImage = new Mat();
            //CvInvoke.Multiply(originalImage, new ScalarArray(new MCvScalar(1, green, 1)), newImage);
            //imageBox1.Image = newImage;
            greenScalarArray = new ScalarArray(new MCvScalar(1, green, 1));
            temp11();
        }

        private void imageBox1_LoadCompleted(object sender, System.ComponentModel.AsyncCompletedEventArgs e)
        {

        }
        private void temp11()
        {
            Mat newImage = new Mat();
            CvInvoke.Multiply(originalImage, greenScalarArray, newImage);
            CvInvoke.Multiply(newImage, redScalarArray, newImage);
            CvInvoke.Multiply(newImage, blueScalarArray, newImage);
            CvInvoke.Add(newImage, brightnessScalarArray, newImage);
            CvInvoke.Multiply(newImage, contrastScalarArray, newImage);
            imageBox1.Image = newImage;
        }

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (imageBox1.Image == null) return;
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                CvInvoke.Imwrite(saveFileDialog1.FileName, imageBox1.Image);
            }
        }

        private void Reset_Click(object sender, EventArgs e)
        {
            currentImage = originalImage.Clone();
            imageBox1.Image = currentImage;
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveImage();
        }

        private void SaveImage()
        {
            if (imageBox1.Image == null)
            {
                MessageBox.Show(
                    "No image to save.",
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            SaveFileDialog saveFileDialog1 = new SaveFileDialog();

            saveFileDialog1.Filter =
                "PNG Image|*.png|" +
                "JPEG Image|*.jpg|" +
                "Bitmap Image|*.bmp";

            saveFileDialog1.Title = "Save Image";

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string path = saveFileDialog1.FileName;

                Mat image = (Mat)imageBox1.Image;

                image.Save(path);

                MessageBox.Show(
                    "Image saved successfully!",
                    "Saved",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        private void Details_Click(object sender, EventArgs e)
        {
            if (fileName == null)
            {
                MessageBox.Show(
                "No image selected!",
                "Warning",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
                );
                return;
            }
            string path = fileName;

            FileInfo file = new FileInfo(path);

            string name = file.Name;
            string extension = file.Extension;
            long sizeBytes = file.Length;
            DateTime created = file.CreationTime;
            DateTime modified = file.LastWriteTime;

            int width = originalImage.Width;
            int height = originalImage.Height;

            MessageBox.Show(
                $"Name: {name}\n" +
                $"Extension: {extension}\n" +
                $"Size: {sizeBytes / 1024.0:F2} KB\n" +
                $"Resolution: {width} x {height}\n" +
                $"Created: {created}\n" +
                $"Modified: {modified}"
            );
        }


        private void quantizationToolStripMenuItem_DropDownItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            Mat processedImage = new Mat();
            double divideWith = 255.0 / (int.Parse(e.ClickedItem.Text) - 1);
            MCvScalar colorScalar = new MCvScalar(divideWith, divideWith, divideWith);
            MCvScalar halfColorScalar = new MCvScalar(divideWith / 2, divideWith / 2, divideWith / 2);
            CvInvoke.Divide(originalImage, new ScalarArray(colorScalar), processedImage);
            CvInvoke.Multiply(processedImage, new ScalarArray(colorScalar), processedImage);
            CvInvoke.Add(processedImage, new ScalarArray(halfColorScalar), processedImage);
            imageBox1.Image = processedImage;
            foreach (ToolStripMenuItem item in quantizationToolStripMenuItem.DropDownItems)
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

        private void graph_3D_Click(object sender, EventArgs e)
        {
            // Instantiate our sleek custom dialog window passing the 3D values and color object
            using (ColorInfoDialog dialog = new ColorInfoDialog())
            {
                // ShowDialog blocks the main window until the user hits OK, making it a true Modal Dialog
                dialog.ShowDialog(this);
            }
        }
    }

}
