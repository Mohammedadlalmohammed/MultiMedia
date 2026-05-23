using Emgu.CV;
using Emgu.CV.Structure;

namespace MultiMedia
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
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
            Reset = new Button();
            channel3TrackBar = new TrackBar();
            channel2TrackBar = new TrackBar();
            channel1TrackBar = new TrackBar();
            saveFileDialog1 = new SaveFileDialog();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)imageBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)channel3TrackBar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)channel2TrackBar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)channel1TrackBar).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, colorToolStripMenuItem, quantizationToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(982, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { openToolStripMenuItem, saveToolStripMenuItem, saveAsToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(46, 24);
            fileToolStripMenuItem.Text = "File";
            // 
            // openToolStripMenuItem
            // 
            openToolStripMenuItem.Name = "openToolStripMenuItem";
            openToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.O;
            openToolStripMenuItem.Size = new Size(231, 26);
            openToolStripMenuItem.Text = "Open";
            openToolStripMenuItem.Click += openToolStripMenuItem_Click;
            // 
            // saveToolStripMenuItem
            // 
            saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            saveToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.S;
            saveToolStripMenuItem.Size = new Size(231, 26);
            saveToolStripMenuItem.Text = "Save";
            saveToolStripMenuItem.Click += saveToolStripMenuItem_Click;
            // 
            // saveAsToolStripMenuItem
            // 
            saveAsToolStripMenuItem.Name = "saveAsToolStripMenuItem";
            saveAsToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.S;
            saveAsToolStripMenuItem.Size = new Size(231, 26);
            saveAsToolStripMenuItem.Text = "Save as";
            saveAsToolStripMenuItem.Click += saveAsToolStripMenuItem_Click;
            // 
            // colorToolStripMenuItem
            // 
            colorToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { yCbCrToolStripMenuItem, lABToolStripMenuItem, yUVToolStripMenuItem, hSVToolStripMenuItem, cMYKToolStripMenuItem, rGBToolStripMenuItem });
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
            // rGBToolStripMenuItem
            // 
            rGBToolStripMenuItem.Checked = true;
            rGBToolStripMenuItem.CheckState = CheckState.Checked;
            rGBToolStripMenuItem.Name = "rGBToolStripMenuItem";
            rGBToolStripMenuItem.Size = new Size(131, 26);
            rGBToolStripMenuItem.Text = "RGB";
            // 
            // quantizationToolStripMenuItem
            // 
            quantizationToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItem2, toolStripMenuItem3, toolStripMenuItem4, toolStripMenuItem5, toolStripMenuItem6, toolStripMenuItem7, toolStripMenuItem8, toolStripMenuItem9 });
            quantizationToolStripMenuItem.Name = "quantizationToolStripMenuItem";
            quantizationToolStripMenuItem.Size = new Size(108, 24);
            quantizationToolStripMenuItem.Text = "Quantization";
            quantizationToolStripMenuItem.DropDownItemClicked += quantizationToolStripMenuItem_DropDownItemClicked;
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Size = new Size(116, 26);
            toolStripMenuItem2.Text = "2";
            // 
            // toolStripMenuItem3
            // 
            toolStripMenuItem3.Name = "toolStripMenuItem3";
            toolStripMenuItem3.Size = new Size(116, 26);
            toolStripMenuItem3.Text = "4";
            // 
            // toolStripMenuItem4
            // 
            toolStripMenuItem4.Name = "toolStripMenuItem4";
            toolStripMenuItem4.Size = new Size(116, 26);
            toolStripMenuItem4.Text = "8";
            // 
            // toolStripMenuItem5
            // 
            toolStripMenuItem5.Name = "toolStripMenuItem5";
            toolStripMenuItem5.Size = new Size(116, 26);
            toolStripMenuItem5.Text = "16";
            // 
            // toolStripMenuItem6
            // 
            toolStripMenuItem6.Name = "toolStripMenuItem6";
            toolStripMenuItem6.Size = new Size(116, 26);
            toolStripMenuItem6.Text = "32";
            // 
            // toolStripMenuItem7
            // 
            toolStripMenuItem7.Name = "toolStripMenuItem7";
            toolStripMenuItem7.Size = new Size(116, 26);
            toolStripMenuItem7.Text = "64";
            // 
            // toolStripMenuItem8
            // 
            toolStripMenuItem8.Name = "toolStripMenuItem8";
            toolStripMenuItem8.Size = new Size(116, 26);
            toolStripMenuItem8.Text = "128";
            // 
            // toolStripMenuItem9
            // 
            toolStripMenuItem9.Checked = true;
            toolStripMenuItem9.CheckState = CheckState.Checked;
            toolStripMenuItem9.Name = "toolStripMenuItem9";
            toolStripMenuItem9.Size = new Size(116, 26);
            toolStripMenuItem9.Text = "256";
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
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
            splitContainer1.Panel2.Controls.Add(Reset);
            splitContainer1.Panel2.Controls.Add(channel3TrackBar);
            splitContainer1.Panel2.Controls.Add(channel2TrackBar);
            splitContainer1.Panel2.Controls.Add(channel1TrackBar);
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
            // Reset
            // 
            Reset.Location = new Point(0, 500);
            Reset.Name = "Reset";
            Reset.Size = new Size(94, 29);
            Reset.TabIndex = 7;
            Reset.Text = "Reset";
            Reset.UseVisualStyleBackColor = true;
            Reset.Click += Reset_Click;
            // 
            // channel3TrackBar
            // 
            channel3TrackBar.Location = new Point(112, 0);
            channel3TrackBar.Maximum = 200;
            channel3TrackBar.Name = "channel3TrackBar";
            channel3TrackBar.Orientation = Orientation.Vertical;
            channel3TrackBar.Size = new Size(56, 200);
            channel3TrackBar.TabIndex = 3;
            channel3TrackBar.Value = 100;
            channel3TrackBar.ValueChanged += channel3_ValueChanged;
            // 
            // channel2TrackBar
            // 
            channel2TrackBar.Location = new Point(56, 0);
            channel2TrackBar.Maximum = 200;
            channel2TrackBar.Name = "channel2TrackBar";
            channel2TrackBar.Orientation = Orientation.Vertical;
            channel2TrackBar.Size = new Size(56, 200);
            channel2TrackBar.TabIndex = 2;
            channel2TrackBar.Value = 100;
            channel2TrackBar.ValueChanged += channel2_ValueChanged;
            // 
            // channel1TrackBar
            // 
            channel1TrackBar.Location = new Point(0, 0);
            channel1TrackBar.Maximum = 200;
            channel1TrackBar.Name = "channel1TrackBar";
            channel1TrackBar.Orientation = Orientation.Vertical;
            channel1TrackBar.Size = new Size(56, 200);
            channel1TrackBar.TabIndex = 1;
            channel1TrackBar.Value = 100;
            channel1TrackBar.ValueChanged += channel1_ValueChanged;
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
            ((System.ComponentModel.ISupportInitialize)channel3TrackBar).EndInit();
            ((System.ComponentModel.ISupportInitialize)channel2TrackBar).EndInit();
            ((System.ComponentModel.ISupportInitialize)channel1TrackBar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private string currentImageColor = "RGB";
        private Mat originalImage;
        private ScalarArray redScalarArray = new ScalarArray(new MCvScalar(1, 1, 1));
        private ScalarArray greenScalarArray = new ScalarArray(new MCvScalar(1, 1, 1));
        private ScalarArray blueScalarArray = new ScalarArray(new MCvScalar(1, 1, 1));
        //private ScalarArray contrastScalarArray = new ScalarArray(new MCvScalar(1, 1, 1));
        //private ScalarArray brightnessScalarArray = new ScalarArray(new MCvScalar(0, 0, 0));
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
        private TrackBar channel1TrackBar;
        private TrackBar channel3TrackBar;
        private TrackBar channel2TrackBar;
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
        // قيم افتراضية: القناة الأولى (مثل H) نجمع عليها 0، القناتين الثانية والثالثة نضرب بـ 1.0 (بدون تغيير)
        private float ch1Val = 0.0f;
        private float ch2Val = 0.0f;
        private float ch3Val = 0.0f;

        // مصفوفات السطوع والتباين الافتراضية لمنع الـ NullReferenceException
        private ScalarArray brightnessScalarArray = new ScalarArray(0);
        private ScalarArray contrastScalarArray = new ScalarArray(1.0);
        private float channel1Offset = 0f;
        private float channel1FactorForCMYK = 1.0f;
        private float channel2Factor = 1.0f;
        private float channel3Factor = 1.0f;
        private float channel1Factor = 1.0f;
        private float channel2Offset = 0f;
        private float channel3Offset = 0f;
        private double brightnessValue = 0;
        private double contrastValue = 1.0;
    }
}