namespace SimplePaint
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            lblAppName = new Label();
            groupBox1 = new GroupBox();
            btnCircle = new Button();
            btnRectangle = new Button();
            btnLine = new Button();
            groupBox2 = new GroupBox();
            cmbColor = new ComboBox();
            groupBox3 = new GroupBox();
            trbLineWidth = new TrackBar();
            btnOpenFile = new Button();
            btnSaveFile = new Button();
            PicCanvas = new PictureBox();
            panelCanvas = new Panel();
            groupBox4 = new GroupBox();
            trbZoom = new TrackBar();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trbLineWidth).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PicCanvas).BeginInit();
            panelCanvas.SuspendLayout();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trbZoom).BeginInit();
            SuspendLayout();
            // 
            // lblAppName
            // 
            lblAppName.AutoSize = true;
            lblAppName.Font = new Font("Times New Roman", 28F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAppName.ForeColor = Color.SlateGray;
            lblAppName.Location = new Point(26, 21);
            lblAppName.Name = "lblAppName";
            lblAppName.Size = new Size(337, 63);
            lblAppName.TabIndex = 0;
            lblAppName.Text = "Simple Paint";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnCircle);
            groupBox1.Controls.Add(btnRectangle);
            groupBox1.Controls.Add(btnLine);
            groupBox1.Font = new Font("맑은 고딕 Semilight", 9F);
            groupBox1.Location = new Point(43, 116);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(356, 95);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "도형 선택";
            // 
            // btnCircle
            // 
            btnCircle.Image = (Image)resources.GetObject("btnCircle.Image");
            btnCircle.ImageAlign = ContentAlignment.TopCenter;
            btnCircle.Location = new Point(239, 30);
            btnCircle.Name = "btnCircle";
            btnCircle.Size = new Size(112, 65);
            btnCircle.TabIndex = 2;
            btnCircle.Text = "원";
            btnCircle.TextAlign = ContentAlignment.BottomCenter;
            btnCircle.UseVisualStyleBackColor = true;
            // 
            // btnRectangle
            // 
            btnRectangle.Image = (Image)resources.GetObject("btnRectangle.Image");
            btnRectangle.ImageAlign = ContentAlignment.TopCenter;
            btnRectangle.Location = new Point(121, 27);
            btnRectangle.Name = "btnRectangle";
            btnRectangle.Size = new Size(112, 68);
            btnRectangle.TabIndex = 1;
            btnRectangle.Text = "사각형";
            btnRectangle.TextAlign = ContentAlignment.BottomCenter;
            btnRectangle.UseVisualStyleBackColor = true;
            // 
            // btnLine
            // 
            btnLine.Font = new Font("맑은 고딕 Semilight", 9F);
            btnLine.Image = (Image)resources.GetObject("btnLine.Image");
            btnLine.ImageAlign = ContentAlignment.TopCenter;
            btnLine.Location = new Point(3, 27);
            btnLine.Name = "btnLine";
            btnLine.Size = new Size(112, 68);
            btnLine.TabIndex = 0;
            btnLine.Text = "직선";
            btnLine.TextAlign = ContentAlignment.BottomCenter;
            btnLine.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(cmbColor);
            groupBox2.Font = new Font("맑은 고딕", 9F, FontStyle.Regular, GraphicsUnit.Point, 129);
            groupBox2.Location = new Point(405, 116);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(195, 95);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "색 선택";
            // 
            // cmbColor
            // 
            cmbColor.FormattingEnabled = true;
            cmbColor.Items.AddRange(new object[] { "Black 검정", "Red 빨강", "Blue 파랑", "Green 녹색" });
            cmbColor.Location = new Point(7, 43);
            cmbColor.Name = "cmbColor";
            cmbColor.Size = new Size(182, 33);
            cmbColor.TabIndex = 0;
            cmbColor.SelectedIndexChanged += cmbColor_SelectedIndexChanged;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(trbLineWidth);
            groupBox3.Font = new Font("맑은 고딕", 9F, FontStyle.Regular, GraphicsUnit.Point, 129);
            groupBox3.Location = new Point(638, 116);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(195, 95);
            groupBox3.TabIndex = 4;
            groupBox3.TabStop = false;
            groupBox3.Text = "선 두께";
            // 
            // trbLineWidth
            // 
            trbLineWidth.Location = new Point(0, 30);
            trbLineWidth.Name = "trbLineWidth";
            trbLineWidth.Size = new Size(183, 69);
            trbLineWidth.TabIndex = 0;
            // 
            // btnOpenFile
            // 
            btnOpenFile.BackColor = Color.LemonChiffon;
            btnOpenFile.ForeColor = Color.Black;
            btnOpenFile.Location = new Point(848, 138);
            btnOpenFile.Name = "btnOpenFile";
            btnOpenFile.Size = new Size(112, 73);
            btnOpenFile.TabIndex = 1;
            btnOpenFile.Text = "열기";
            btnOpenFile.UseVisualStyleBackColor = false;
            // 
            // btnSaveFile
            // 
            btnSaveFile.BackColor = Color.LightSteelBlue;
            btnSaveFile.Location = new Point(966, 138);
            btnSaveFile.Name = "btnSaveFile";
            btnSaveFile.Size = new Size(112, 73);
            btnSaveFile.TabIndex = 5;
            btnSaveFile.Text = "저장";
            btnSaveFile.UseVisualStyleBackColor = false;
            // 
            // PicCanvas
            // 
            PicCanvas.BackColor = SystemColors.ButtonHighlight;
            PicCanvas.BorderStyle = BorderStyle.FixedSingle;
            PicCanvas.Location = new Point(3, 12);
            PicCanvas.Name = "PicCanvas";
            PicCanvas.Size = new Size(1555, 639);
            PicCanvas.TabIndex = 6;
            PicCanvas.TabStop = false;
            PicCanvas.Click += PicCanvas_Click;
            // 
            // panelCanvas
            // 
            panelCanvas.AutoScroll = true;
            panelCanvas.Controls.Add(PicCanvas);
            panelCanvas.Location = new Point(26, 233);
            panelCanvas.Name = "panelCanvas";
            panelCanvas.Size = new Size(1561, 654);
            panelCanvas.TabIndex = 7;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(trbZoom);
            groupBox4.Font = new Font("맑은 고딕", 9F, FontStyle.Regular, GraphicsUnit.Point, 129);
            groupBox4.Location = new Point(1153, 116);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(195, 95);
            groupBox4.TabIndex = 5;
            groupBox4.TabStop = false;
            groupBox4.Text = "이미지 크기";
            // 
            // trbZoom
            // 
            trbZoom.Location = new Point(0, 30);
            trbZoom.Name = "trbZoom";
            trbZoom.Size = new Size(183, 69);
            trbZoom.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1599, 899);
            Controls.Add(groupBox4);
            Controls.Add(panelCanvas);
            Controls.Add(btnSaveFile);
            Controls.Add(btnOpenFile);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(lblAppName);
            Name = "Form1";
            Text = "Simple Paint v2.0";
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trbLineWidth).EndInit();
            ((System.ComponentModel.ISupportInitialize)PicCanvas).EndInit();
            panelCanvas.ResumeLayout(false);
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trbZoom).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAppName;
        private GroupBox groupBox1;
        private Button btnCircle;
        private Button btnRectangle;
        private Button btnLine;
        private GroupBox groupBox2;
        private ComboBox cmbColor;
        private GroupBox groupBox3;
        private TrackBar trbLineWidth;
        private Button btnOpenFile;
        private Button btnSaveFile;
        private PictureBox PicCanvas;
        private Panel panelCanvas;
        private GroupBox groupBox4;
        private TrackBar trbZoom;
    }
}
