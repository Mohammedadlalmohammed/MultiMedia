using Emgu.CV;
using Emgu.CV.Structure;
using FluentSharp.WinForms;
using MaterialSkin.Controls;
using O2.DotNetWrappers.ExtensionMethods;


namespace MultiMedia
{
    partial class Form1
    {
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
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
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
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
            saveFileDialog1 = new SaveFileDialog();
            graph_3D = new Button();
            materialSlider2 = new MaterialSlider();
            materialLabel3 = new MaterialLabel();
            materialSlider3 = new MaterialSlider();
            materialLabel2 = new MaterialLabel();
            materialSlider1 = new MaterialSlider();
            materialLabel1 = new MaterialLabel();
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
            openToolStripMenuItem.ForeColor = Color.Black;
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
            yCbCrToolStripMenuItem.Size = new Size(131, 26);
            yCbCrToolStripMenuItem.Text = "YCbCr";
            // 
            // lABToolStripMenuItem
            // 
            lABToolStripMenuItem.Size = new Size(131, 26);
            lABToolStripMenuItem.Text = "LAB";
            // 
            // yUVToolStripMenuItem
            // 
            yUVToolStripMenuItem.Size = new Size(131, 26);
            yUVToolStripMenuItem.Text = "YUV";
            // 
            // hSVToolStripMenuItem
            // 
            hSVToolStripMenuItem.Name = "hSVToolStripMenuItem";
            hSVToolStripMenuItem.Text = "HSV";
            // 
            // cMYKToolStripMenuItem
            // 
            cMYKToolStripMenuItem.Size = new Size(131, 26);
            cMYKToolStripMenuItem.Text = "CMYK";
            // 
            // rGBToolStripMenuItem
            // 
            rGBToolStripMenuItem.Checked = true;
            rGBToolStripMenuItem.CheckState = CheckState.Checked;
            rGBToolStripMenuItem.Name = "rGBToolStripMenuItem";
            rGBToolStripMenuItem.Size = new Size(131, 26);
            splitContainer1.Panel2.Controls.Add(materialSlider3);
            splitContainer1.Panel2.Controls.Add(materialLabel3);
            splitContainer1.Panel2.Controls.Add(materialSlider2);
            splitContainer1.Panel2.Controls.Add(materialLabel2);
            splitContainer1.Panel2.Controls.Add(materialSlider1);
            splitContainer1.Panel2.Controls.Add(materialLabel1);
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
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)imageBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private string currentImageColor = "RGB";
        private Mat originalImage;
        private Mat currentImage;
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
        private Button details_button;
        private RgbCubePanel rgbPanel;
        private Button graph_3D;
        private double divideWith = 1;
        private MaterialLabel materialLabel1;
        private MaterialLabel materialLabel3;
        private MaterialLabel materialLabel2;
    }
}