using Emgu.CV;
using Emgu.CV.Structure;
using FluentSharp.WinForms;
using MaterialSkin.Controls;
using O2.DotNetWrappers.ExtensionMethods;

namespace MultiMedia
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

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
            materialSlider2 = new MaterialSlider();
            materialLabel3 = new MaterialLabel();
            materialSlider3 = new MaterialSlider();
            materialLabel2 = new MaterialLabel();
            materialSlider1 = new MaterialSlider();
            materialLabel1 = new MaterialLabel();
            Reset = new Button();
            details_button = new Button();
            graph_3D = new Button();
            saveFileDialog1 = new SaveFileDialog();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)imageBox1).BeginInit();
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
            openToolStripMenuItem.ForeColor = Color.Black;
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
            splitContainer1.Panel2.Controls.Add(graph_3D);
            splitContainer1.Panel2.Controls.Add(details_button);
            splitContainer1.Panel2.Controls.Add(Reset);
            splitContainer1.Panel2.Controls.Add(materialSlider3);
            splitContainer1.Panel2.Controls.Add(materialLabel3);
            splitContainer1.Panel2.Controls.Add(materialSlider2);
            splitContainer1.Panel2.Controls.Add(materialLabel2);
            splitContainer1.Panel2.Controls.Add(materialSlider1);
            splitContainer1.Panel2.Controls.Add(materialLabel1);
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
            // materialSlider2
            // 
            materialSlider2.Depth = 0;
            materialSlider2.Dock = DockStyle.Top;
            materialSlider2.ForeColor = Color.FromArgb(222, 0, 0, 0);
            materialSlider2.Location = new Point(0, 78);
            materialSlider2.MouseState = MaterialSkin.MouseState.HOVER;
            materialSlider2.Name = "materialSlider2";
            materialSlider2.RangeMax = 200;
            materialSlider2.ShowValue = false;
            materialSlider2.Size = new Size(178, 40);
            materialSlider2.TabIndex = 3;
            materialSlider2.Text = "blue";
            materialSlider2.Value = 100;
            materialSlider2.onValueChanged += materialSlider_onValueChanged;
            // 
            // materialLabel3
            // 
            materialLabel3.Depth = 0;
            materialLabel3.Dock = DockStyle.Top;
            materialLabel3.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel3.Location = new Point(0, 118);
            materialLabel3.MouseState = MaterialSkin.MouseState.HOVER;
            materialLabel3.Name = "materialLabel3";
            materialLabel3.Size = new Size(178, 19);
            materialLabel3.TabIndex = 9;
            materialLabel3.Text = "100";
            materialLabel3.TextAlign = ContentAlignment.TopCenter;
            // 
            // materialSlider3
            // 
            materialSlider3.Depth = 0;
            materialSlider3.Dock = DockStyle.Top;
            materialSlider3.ForeColor = Color.FromArgb(222, 0, 0, 0);
            materialSlider3.Location = new Point(0, 137);
            materialSlider3.MouseState = MaterialSkin.MouseState.HOVER;
            materialSlider3.Name = "materialSlider3";
            materialSlider3.RangeMax = 200;
            materialSlider3.ShowValue = false;
            materialSlider3.Size = new Size(178, 40);
            materialSlider3.TabIndex = 2;
            materialSlider3.Text = "green";
            materialSlider3.Value = 100;
            materialSlider3.onValueChanged += materialSlider_onValueChanged;
            // 
            // materialLabel2
            // 
            materialLabel2.Depth = 0;
            materialLabel2.Dock = DockStyle.Top;
            materialLabel2.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel2.Location = new Point(0, 59);
            materialLabel2.MouseState = MaterialSkin.MouseState.HOVER;
            materialLabel2.Name = "materialLabel2";
            materialLabel2.Size = new Size(178, 19);
            materialLabel2.TabIndex = 8;
            materialLabel2.Text = "100";
            materialLabel2.TextAlign = ContentAlignment.TopCenter;
            // 
            // materialSlider1
            // 
            materialSlider1.Depth = 0;
            materialSlider1.Dock = DockStyle.Top;
            materialSlider1.ForeColor = Color.FromArgb(222, 0, 0, 0);
            materialSlider1.Location = new Point(0, 19);
            materialSlider1.MouseState = MaterialSkin.MouseState.HOVER;
            materialSlider1.Name = "materialSlider1";
            materialSlider1.RangeMax = 200;
            materialSlider1.ShowValue = false;
            materialSlider1.Size = new Size(178, 40);
            materialSlider1.TabIndex = 7;
            materialSlider1.Text = "red";
            materialSlider1.Value = 100;
            materialSlider1.ValueMax = 200;
            materialSlider1.onValueChanged += materialSlider_onValueChanged;
            // 
            // materialLabel1
            // 
            materialLabel1.Depth = 0;
            materialLabel1.Dock = DockStyle.Top;
            materialLabel1.Font = new Font("Roboto", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
            materialLabel1.Location = new Point(0, 0);
            materialLabel1.MouseState = MaterialSkin.MouseState.HOVER;
            materialLabel1.Name = "materialLabel1";
            materialLabel1.Size = new Size(178, 19);
            materialLabel1.TabIndex = 1;
            materialLabel1.Text = "100";
            materialLabel1.TextAlign = ContentAlignment.TopCenter;
            // 
            // Reset
            // 
            Reset.AutoSize = true;
            Reset.Location = new Point(8, 210);
            Reset.Name = "Reset";
            Reset.Size = new Size(75, 30);
            Reset.TabIndex = 10;
            Reset.Text = "Reset";
            Reset.UseVisualStyleBackColor = true;
            Reset.Click += Reset_Click;
            // 
            // details_button
            // 
            details_button.AutoSize = true;
            details_button.Location = new Point(89, 210);
            details_button.Name = "details_button";
            details_button.Size = new Size(75, 30);
            details_button.TabIndex = 11;
            details_button.Text = "Details";
            details_button.UseVisualStyleBackColor = true;
            details_button.Click += Details_Click;
            // 
            // graph_3D
            // 
            graph_3D.AutoSize = true;
            graph_3D.Location = new Point(8, 250);
            graph_3D.Name = "graph_3D";
            graph_3D.Size = new Size(156, 30);
            graph_3D.TabIndex = 12;
            graph_3D.Text = "3D Graph";
            graph_3D.UseVisualStyleBackColor = true;
            graph_3D.Click += graph_3D_Click;
            // 
            // saveFileDialog1
            // 
            saveFileDialog1.Filter = resources.GetString("saveFileDialog1.Filter");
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
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private string currentImageColor = "RGB";
        private Mat originalImage;
        private ScalarArray redScalarArray = new ScalarArray(new MCvScalar(1, 1, 1));
        private ScalarArray greenScalarArray = new ScalarArray(new MCvScalar(1, 1, 1));
        private ScalarArray blueScalarArray = new ScalarArray(new MCvScalar(1, 1, 1));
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
        private MaterialSlider materialSlider1;
        private MaterialSlider materialSlider2;
        private MaterialSlider materialSlider3;
        private string label1;
        private string label2;
        private string label3;
        private ToolStripMenuItem saveAsToolStripMenuItem;
        private SaveFileDialog saveFileDialog1;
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
        private double divideWith = 1;
        private MaterialLabel materialLabel1;
        private MaterialLabel materialLabel3;
        private MaterialLabel materialLabel2;
        private Button Reset;
        private Button details_button;
        private Button graph_3D;
    }
}
