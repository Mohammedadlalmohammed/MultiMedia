using Emgu.CV;
using Emgu.CV.Structure;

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
            saveToolStripMenuItem = new ToolStripMenuItem();
            saveAsToolStripMenuItem = new ToolStripMenuItem();
            colorToolStripMenuItem = new ToolStripMenuItem();
            yCbCrToolStripMenuItem = new ToolStripMenuItem();
            lABToolStripMenuItem = new ToolStripMenuItem();
            yUVToolStripMenuItem = new ToolStripMenuItem();
            hSVToolStripMenuItem = new ToolStripMenuItem();
            cMYKToolStripMenuItem = new ToolStripMenuItem();
            rGBToolStripMenuItem = new ToolStripMenuItem();
            quantizationToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem2 = new ToolStripMenuItem();
            toolStripMenuItem3 = new ToolStripMenuItem();
            toolStripMenuItem4 = new ToolStripMenuItem();
            toolStripMenuItem5 = new ToolStripMenuItem();
            toolStripMenuItem6 = new ToolStripMenuItem();
            toolStripMenuItem7 = new ToolStripMenuItem();
            toolStripMenuItem8 = new ToolStripMenuItem();
            toolStripMenuItem9 = new ToolStripMenuItem();
            openFileDialog1 = new OpenFileDialog();
            splitContainer1 = new SplitContainer();
            imageBox1 = new Emgu.CV.UI.ImageBox();
            details_button = new Button();
            Reset = new Button();
            blue1 = new TrackBar();
            green1 = new TrackBar();
            brightness1 = new TrackBar();
            red1 = new TrackBar();
            contrast1 = new TrackBar();
            saveFileDialog1 = new SaveFileDialog();
            graph_3D = new Button();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)imageBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)blue1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)green1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)brightness1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)red1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)contrast1).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, colorToolStripMenuItem, quantizationToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(982, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { openToolStripMenuItem, saveToolStripMenuItem, saveAsToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(37, 20);
            fileToolStripMenuItem.Text = "File";
            // 
            // openToolStripMenuItem
            // 
            openToolStripMenuItem.Name = "openToolStripMenuItem";
            openToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.O;
            openToolStripMenuItem.Size = new Size(184, 22);
            openToolStripMenuItem.Text = "Open";
            openToolStripMenuItem.Click += openToolStripMenuItem_Click;
            // 
            // saveToolStripMenuItem
            // 
            saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            saveToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.S;
            saveToolStripMenuItem.Size = new Size(184, 22);
            saveToolStripMenuItem.Text = "Save";
            saveToolStripMenuItem.Click += saveToolStripMenuItem_Click;
            // 
            // saveAsToolStripMenuItem
            // 
            saveAsToolStripMenuItem.Name = "saveAsToolStripMenuItem";
            saveAsToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.S;
            saveAsToolStripMenuItem.Size = new Size(184, 22);
            saveAsToolStripMenuItem.Text = "Save as";
            saveAsToolStripMenuItem.Click += saveAsToolStripMenuItem_Click;
            // 
            // colorToolStripMenuItem
            // 
            colorToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { yCbCrToolStripMenuItem, lABToolStripMenuItem, yUVToolStripMenuItem, hSVToolStripMenuItem, cMYKToolStripMenuItem, rGBToolStripMenuItem });
            colorToolStripMenuItem.Name = "colorToolStripMenuItem";
            colorToolStripMenuItem.Size = new Size(48, 20);
            colorToolStripMenuItem.Text = "Color";
            colorToolStripMenuItem.DropDownItemClicked += colorToolStripMenuItem_DropDownItemClicked;
            // 
            // yCbCrToolStripMenuItem
            // 
            yCbCrToolStripMenuItem.Name = "yCbCrToolStripMenuItem";
            yCbCrToolStripMenuItem.Size = new Size(108, 22);
            yCbCrToolStripMenuItem.Text = "YCbCr";
            // 
            // lABToolStripMenuItem
            // 
            lABToolStripMenuItem.Name = "lABToolStripMenuItem";
            lABToolStripMenuItem.Size = new Size(108, 22);
            lABToolStripMenuItem.Text = "LAB";
            // 
            // yUVToolStripMenuItem
            // 
            yUVToolStripMenuItem.Name = "yUVToolStripMenuItem";
            yUVToolStripMenuItem.Size = new Size(108, 22);
            yUVToolStripMenuItem.Text = "YUV";
            // 
            // hSVToolStripMenuItem
            // 
            hSVToolStripMenuItem.Name = "hSVToolStripMenuItem";
            hSVToolStripMenuItem.Size = new Size(108, 22);
            hSVToolStripMenuItem.Text = "HSV";
            // 
            // cMYKToolStripMenuItem
            // 
            cMYKToolStripMenuItem.Name = "cMYKToolStripMenuItem";
            cMYKToolStripMenuItem.Size = new Size(108, 22);
            cMYKToolStripMenuItem.Text = "CMYK";
            // 
            // rGBToolStripMenuItem
            // 
            rGBToolStripMenuItem.Name = "rGBToolStripMenuItem";
            rGBToolStripMenuItem.Size = new Size(108, 22);
            rGBToolStripMenuItem.Text = "RGB";
            // 
            // quantizationToolStripMenuItem
            // 
            quantizationToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItem2, toolStripMenuItem3, toolStripMenuItem4, toolStripMenuItem5, toolStripMenuItem6, toolStripMenuItem7, toolStripMenuItem8, toolStripMenuItem9 });
            quantizationToolStripMenuItem.Name = "quantizationToolStripMenuItem";
            quantizationToolStripMenuItem.Size = new Size(87, 20);
            quantizationToolStripMenuItem.Text = "Quantization";
            quantizationToolStripMenuItem.DropDownItemClicked += quantizationToolStripMenuItem_DropDownItemClicked;
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Size = new Size(92, 22);
            toolStripMenuItem2.Text = "2";
            // 
            // toolStripMenuItem3
            // 
            toolStripMenuItem3.Name = "toolStripMenuItem3";
            toolStripMenuItem3.Size = new Size(92, 22);
            toolStripMenuItem3.Text = "4";
            // 
            // toolStripMenuItem4
            // 
            toolStripMenuItem4.Name = "toolStripMenuItem4";
            toolStripMenuItem4.Size = new Size(92, 22);
            toolStripMenuItem4.Text = "8";
            // 
            // toolStripMenuItem5
            // 
            toolStripMenuItem5.Name = "toolStripMenuItem5";
            toolStripMenuItem5.Size = new Size(92, 22);
            toolStripMenuItem5.Text = "16";
            // 
            // toolStripMenuItem6
            // 
            toolStripMenuItem6.Name = "toolStripMenuItem6";
            toolStripMenuItem6.Size = new Size(92, 22);
            toolStripMenuItem6.Text = "32";
            // 
            // toolStripMenuItem7
            // 
            toolStripMenuItem7.Name = "toolStripMenuItem7";
            toolStripMenuItem7.Size = new Size(92, 22);
            toolStripMenuItem7.Text = "64";
            // 
            // toolStripMenuItem8
            // 
            toolStripMenuItem8.Name = "toolStripMenuItem8";
            toolStripMenuItem8.Size = new Size(92, 22);
            toolStripMenuItem8.Text = "128";
            // 
            // toolStripMenuItem9
            // 
            toolStripMenuItem9.Name = "toolStripMenuItem9";
            toolStripMenuItem9.Size = new Size(92, 22);
            toolStripMenuItem9.Text = "256";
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
            splitContainer1.Location = new Point(0, 24);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(imageBox1);
            splitContainer1.Panel1MinSize = 40;
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(graph_3D);
            splitContainer1.Panel2.Controls.Add(details_button);
            splitContainer1.Panel2.Controls.Add(Reset);
            splitContainer1.Panel2.Controls.Add(blue1);
            splitContainer1.Panel2.Controls.Add(green1);
            splitContainer1.Panel2.Controls.Add(brightness1);
            splitContainer1.Panel2.Controls.Add(red1);
            splitContainer1.Panel2.Controls.Add(contrast1);
            splitContainer1.Panel2MinSize = 40;
            splitContainer1.Size = new Size(982, 929);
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
            imageBox1.Size = new Size(800, 929);
            imageBox1.SizeMode = PictureBoxSizeMode.Zoom;
            imageBox1.TabIndex = 2;
            imageBox1.TabStop = false;
            imageBox1.LoadCompleted += imageBox1_LoadCompleted;
            imageBox1.DragDrop += imageBox1_DragDrop;
            imageBox1.DragEnter += imageBox1_DragEnter;
            // 
            // details_button
            // 
            details_button.AutoSize = true;
            details_button.Location = new Point(91, 500);
            details_button.Name = "details_button";
            details_button.Size = new Size(84, 29);
            details_button.TabIndex = 8;
            details_button.Text = "Details";
            details_button.UseVisualStyleBackColor = true;
            details_button.Click += Details_Click;
            // 
            // Reset
            // 
            Reset.AutoSize = true;
            Reset.Location = new Point(0, 500);
            Reset.Name = "Reset";
            Reset.Size = new Size(85, 29);
            Reset.TabIndex = 7;
            Reset.Text = "Reset";
            Reset.UseVisualStyleBackColor = true;
            Reset.Click += Reset_Click;
            // 
            // blue1
            // 
            blue1.Location = new Point(56, 200);
            blue1.Maximum = 200;
            blue1.Name = "blue1";
            blue1.Orientation = Orientation.Vertical;
            blue1.Size = new Size(45, 200);
            blue1.TabIndex = 6;
            blue1.Value = 100;
            blue1.ValueChanged += blue_ValueChanged;
            // 
            // green1
            // 
            green1.Location = new Point(0, 200);
            green1.Maximum = 200;
            green1.Name = "green1";
            green1.Orientation = Orientation.Vertical;
            green1.Size = new Size(45, 200);
            green1.TabIndex = 5;
            green1.Value = 100;
            green1.ValueChanged += green_ValueChanged;
            // 
            // brightness1
            // 
            brightness1.Location = new Point(56, 0);
            brightness1.Maximum = 200;
            brightness1.Name = "brightness1";
            brightness1.Orientation = Orientation.Vertical;
            brightness1.Size = new Size(45, 200);
            brightness1.TabIndex = 4;
            brightness1.Value = 100;
            brightness1.ValueChanged += brightness1_ValueChanged;
            // 
            // red1
            // 
            red1.Location = new Point(112, 0);
            red1.Maximum = 200;
            red1.Name = "red1";
            red1.Orientation = Orientation.Vertical;
            red1.Size = new Size(45, 200);
            red1.TabIndex = 3;
            red1.Value = 100;
            red1.ValueChanged += red_ValueChanged;
            // 
            // contrast1
            // 
            contrast1.LargeChange = 8;
            contrast1.Location = new Point(0, 0);
            contrast1.Maximum = 200;
            contrast1.Name = "contrast1";
            contrast1.Orientation = Orientation.Vertical;
            contrast1.Size = new Size(45, 200);
            contrast1.TabIndex = 2;
            contrast1.Value = 100;
            contrast1.ValueChanged += contrast1_ValueChanged;
            // 
            // saveFileDialog1
            // 
            saveFileDialog1.Filter = resources.GetString("saveFileDialog1.Filter");
            // 
            // graph_3D
            // 
            graph_3D.Location = new Point(0, 535);
            graph_3D.Name = "graph_3D";
            graph_3D.Size = new Size(85, 23);
            graph_3D.TabIndex = 9;
            graph_3D.Text = "3D Graph";
            graph_3D.UseVisualStyleBackColor = true;
            graph_3D.Click += graph_3D_Click;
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
            ((System.ComponentModel.ISupportInitialize)blue1).EndInit();
            ((System.ComponentModel.ISupportInitialize)green1).EndInit();
            ((System.ComponentModel.ISupportInitialize)brightness1).EndInit();
            ((System.ComponentModel.ISupportInitialize)red1).EndInit();
            ((System.ComponentModel.ISupportInitialize)contrast1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private string currentImageColor;
        private Mat originalImage;
        private Mat currentImage;
        private ScalarArray redScalarArray = new ScalarArray(new MCvScalar(1, 1, 1));
        private ScalarArray greenScalarArray = new ScalarArray(new MCvScalar(1, 1, 1));
        private ScalarArray blueScalarArray = new ScalarArray(new MCvScalar(1, 1, 1));
        private ScalarArray contrastScalarArray = new ScalarArray(new MCvScalar(1, 1, 1));
        private ScalarArray brightnessScalarArray = new ScalarArray(new MCvScalar(0, 0, 0));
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
        private ToolStripMenuItem saveAsToolStripMenuItem;
        private SaveFileDialog saveFileDialog1;
        private Button Reset;
        private string fileName;
        private ToolStripMenuItem saveToolStripMenuItem;
        private ToolStripMenuItem quantizationToolStripMenuItem;
        private ToolStripMenuItem toolStripMenuItem2;
        private ToolStripMenuItem toolStripMenuItem3;
        private ToolStripMenuItem toolStripMenuItem4;
        private ToolStripMenuItem toolStripMenuItem5;
        private ToolStripMenuItem toolStripMenuItem6;
        private ToolStripMenuItem toolStripMenuItem7;
        private ToolStripMenuItem toolStripMenuItem8;
        private ToolStripMenuItem toolStripMenuItem9;
        private ToolStripMenuItem rGBToolStripMenuItem;
        private Button details_button;
        private RgbCubePanel rgbPanel;
        private Button graph_3D;
    }
}
