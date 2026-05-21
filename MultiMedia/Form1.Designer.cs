using Emgu.CV;

namespace MultiMedia
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            openToolStripMenuItem = new ToolStripMenuItem();
            colorToolStripMenuItem = new ToolStripMenuItem();
            yCbCrToolStripMenuItem = new ToolStripMenuItem();
            lABToolStripMenuItem = new ToolStripMenuItem();
            yUVToolStripMenuItem = new ToolStripMenuItem();
            hSVToolStripMenuItem = new ToolStripMenuItem();
            cMYKToolStripMenuItem = new ToolStripMenuItem();
            openFileDialog1 = new OpenFileDialog();
            splitContainer1 = new SplitContainer();
            imageBox1 = new Emgu.CV.UI.ImageBox();
            brightness1 = new TrackBar();
            red1 = new TrackBar();
            contrast1 = new TrackBar();
            green1 = new TrackBar();
            blue1 = new TrackBar();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)imageBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)brightness1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)red1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)contrast1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)green1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)blue1).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, colorToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(982, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { openToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(46, 24);
            fileToolStripMenuItem.Text = "File";
            // 
            // openToolStripMenuItem
            // 
            openToolStripMenuItem.Name = "openToolStripMenuItem";
            openToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.O;
            openToolStripMenuItem.Size = new Size(181, 26);
            openToolStripMenuItem.Text = "Open";
            openToolStripMenuItem.Click += openToolStripMenuItem_Click;
            // 
            // colorToolStripMenuItem
            // 
            colorToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { yCbCrToolStripMenuItem, lABToolStripMenuItem, yUVToolStripMenuItem, hSVToolStripMenuItem, cMYKToolStripMenuItem });
            colorToolStripMenuItem.Name = "colorToolStripMenuItem";
            colorToolStripMenuItem.Size = new Size(59, 24);
            colorToolStripMenuItem.Text = "Color";
            colorToolStripMenuItem.DropDownItemClicked += colorToolStripMenuItem_DropDownItemClicked;
            // 
            // yCbCrToolStripMenuItem
            // 
            yCbCrToolStripMenuItem.Name = "yCbCrToolStripMenuItem";
            yCbCrToolStripMenuItem.Size = new Size(131, 26);
            yCbCrToolStripMenuItem.Text = "YCbCr";
            // 
            // lABToolStripMenuItem
            // 
            lABToolStripMenuItem.Name = "lABToolStripMenuItem";
            lABToolStripMenuItem.Size = new Size(131, 26);
            lABToolStripMenuItem.Text = "LAB";
            // 
            // yUVToolStripMenuItem
            // 
            yUVToolStripMenuItem.Name = "yUVToolStripMenuItem";
            yUVToolStripMenuItem.Size = new Size(131, 26);
            yUVToolStripMenuItem.Text = "YUV";
            // 
            // hSVToolStripMenuItem
            // 
            hSVToolStripMenuItem.Name = "hSVToolStripMenuItem";
            hSVToolStripMenuItem.Size = new Size(131, 26);
            hSVToolStripMenuItem.Text = "HSV";
            // 
            // cMYKToolStripMenuItem
            // 
            cMYKToolStripMenuItem.Name = "cMYKToolStripMenuItem";
            cMYKToolStripMenuItem.Size = new Size(131, 26);
            cMYKToolStripMenuItem.Text = "CMYK";
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            openFileDialog1.Filter = resources.GetString("openFileDialog1.Filter");
            openFileDialog1.FilterIndex = 11;
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 28);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(imageBox1);
            splitContainer1.Panel1MinSize = 40;
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(blue1);
            splitContainer1.Panel2.Controls.Add(green1);
            splitContainer1.Panel2.Controls.Add(brightness1);
            splitContainer1.Panel2.Controls.Add(red1);
            splitContainer1.Panel2.Controls.Add(contrast1);
            splitContainer1.Panel2MinSize = 40;
            splitContainer1.Size = new Size(982, 925);
            splitContainer1.SplitterDistance = 800;
            splitContainer1.TabIndex = 3;
            // 
            // imageBox1
            // 
            imageBox1.AllowDrop = true;
            imageBox1.Dock = DockStyle.Fill;
            imageBox1.FunctionalMode = Emgu.CV.UI.ImageBox.FunctionalModeOption.Minimum;
            imageBox1.Location = new Point(0, 0);
            imageBox1.Name = "imageBox1";
            imageBox1.Size = new Size(800, 925);
            imageBox1.SizeMode = PictureBoxSizeMode.Zoom;
            imageBox1.TabIndex = 2;
            imageBox1.TabStop = false;
            imageBox1.DragDrop += imageBox1_DragDrop;
            imageBox1.DragEnter += imageBox1_DragEnter;
            // 
            // brightness1
            // 
            brightness1.Location = new Point(56, 0);
            brightness1.Maximum = 200;
            brightness1.Name = "brightness1";
            brightness1.Orientation = Orientation.Vertical;
            brightness1.Size = new Size(56, 200);
            brightness1.TabIndex = 4;
            brightness1.ValueChanged += brightness1_ValueChanged;
            // 
            // red1
            // 
            red1.Location = new Point(112, 0);
            red1.Maximum = 200;
            red1.Name = "red1";
            red1.Orientation = Orientation.Vertical;
            red1.Size = new Size(56, 200);
            red1.TabIndex = 3;
            red1.ValueChanged += red_ValueChanged;
            // 
            // contrast1
            // 
            contrast1.LargeChange = 8;
            contrast1.Location = new Point(0, 0);
            contrast1.Maximum = 200;
            contrast1.Name = "contrast1";
            contrast1.Orientation = Orientation.Vertical;
            contrast1.Size = new Size(56, 200);
            contrast1.TabIndex = 2;
            contrast1.Value = 1;
            contrast1.ValueChanged += contrast1_ValueChanged;
            // 
            // green1
            // 
            green1.Location = new Point(0, 200);
            green1.Maximum = 200;
            green1.Name = "green1";
            green1.Orientation = Orientation.Vertical;
            green1.Size = new Size(56, 200);
            green1.TabIndex = 5;
            green1.ValueChanged += green_ValueChanged;
            // 
            // blue1
            // 
            blue1.Location = new Point(56, 200);
            blue1.Maximum = 200;
            blue1.Name = "blue1";
            blue1.Orientation = Orientation.Vertical;
            blue1.Size = new Size(56, 200);
            blue1.TabIndex = 6;
            blue1.ValueChanged += blue_ValueChanged;
            // 
            // Form1
            // 
            ClientSize = new Size(982, 953);
            Controls.Add(splitContainer1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            WindowState = FormWindowState.Maximized;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)imageBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)brightness1).EndInit();
            ((System.ComponentModel.ISupportInitialize)red1).EndInit();
            ((System.ComponentModel.ISupportInitialize)contrast1).EndInit();
            ((System.ComponentModel.ISupportInitialize)green1).EndInit();
            ((System.ComponentModel.ISupportInitialize)blue1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private string currentImageColor;
        private Mat originalImage;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem openToolStripMenuItem;
        private OpenFileDialog openFileDialog1;
        private ToolStripMenuItem colorToolStripMenuItem;
        private ToolStripMenuItem yCbCrToolStripMenuItem;
        private ToolStripMenuItem lABToolStripMenuItem;
        private ToolStripMenuItem yUVToolStripMenuItem;
        private ToolStripMenuItem hSVToolStripMenuItem;
        private ToolStripMenuItem cMYKToolStripMenuItem;
        private SplitContainer splitContainer1;
        private Emgu.CV.UI.ImageBox imageBox1;
        private TrackBar brightness1;
        private TrackBar red1;
        private TrackBar contrast1;
        private TrackBar blue1;
        private TrackBar green1;
    }
}
