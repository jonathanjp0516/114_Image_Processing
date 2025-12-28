namespace HW04
{
    partial class FormHW5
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
            tableLayoutPanel1 = new TableLayoutPanel();
            picOriginal = new PictureBox();
            picResult = new PictureBox();
            btnLoad = new Button();
            gBoxPreviewFilter = new GroupBox();
            btnPrewittV = new Button();
            btnPrewittH = new Button();
            btnPrewittDiag = new Button();
            btnPrewittAll = new Button();
            gBoxSobelFilter = new GroupBox();
            btnSobelV = new Button();
            btnSobelH = new Button();
            btnSobelDiag = new Button();
            btnSobelAll = new Button();
            gBoxLaplacianFilter = new GroupBox();
            btnLaplacianA = new Button();
            btnLaplacianB = new Button();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picOriginal).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picResult).BeginInit();
            gBoxPreviewFilter.SuspendLayout();
            gBoxSobelFilter.SuspendLayout();
            gBoxLaplacianFilter.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(picOriginal, 0, 0);
            tableLayoutPanel1.Controls.Add(picResult, 1, 0);
            tableLayoutPanel1.Location = new Point(12, 12);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(512, 256);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // picOriginal
            // 
            picOriginal.Location = new Point(3, 3);
            picOriginal.Name = "picOriginal";
            picOriginal.Size = new Size(250, 250);
            picOriginal.TabIndex = 0;
            picOriginal.TabStop = false;
            // 
            // picResult
            // 
            picResult.Location = new Point(259, 3);
            picResult.Name = "picResult";
            picResult.Size = new Size(250, 250);
            picResult.TabIndex = 1;
            picResult.TabStop = false;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(552, 15);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(94, 29);
            btnLoad.TabIndex = 1;
            btnLoad.Text = "Load";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // gBoxPreviewFilter
            // 
            gBoxPreviewFilter.Controls.Add(btnPrewittAll);
            gBoxPreviewFilter.Controls.Add(btnPrewittDiag);
            gBoxPreviewFilter.Controls.Add(btnPrewittH);
            gBoxPreviewFilter.Controls.Add(btnPrewittV);
            gBoxPreviewFilter.Location = new Point(543, 65);
            gBoxPreviewFilter.Name = "gBoxPreviewFilter";
            gBoxPreviewFilter.Size = new Size(113, 169);
            gBoxPreviewFilter.TabIndex = 2;
            gBoxPreviewFilter.TabStop = false;
            gBoxPreviewFilter.Text = "PreviewFilter";
            // 
            // btnPrewittV
            // 
            btnPrewittV.Location = new Point(9, 26);
            btnPrewittV.Name = "btnPrewittV";
            btnPrewittV.Size = new Size(94, 29);
            btnPrewittV.TabIndex = 0;
            btnPrewittV.Text = "Vertical";
            btnPrewittV.UseVisualStyleBackColor = true;
            btnPrewittV.Click += btnPrewittV_Click;
            // 
            // btnPrewittH
            // 
            btnPrewittH.Location = new Point(9, 61);
            btnPrewittH.Name = "btnPrewittH";
            btnPrewittH.Size = new Size(94, 29);
            btnPrewittH.TabIndex = 1;
            btnPrewittH.Text = "Horizontal";
            btnPrewittH.UseVisualStyleBackColor = true;
            btnPrewittH.Click += btnPrewittH_Click;
            // 
            // btnPrewittDiag
            // 
            btnPrewittDiag.Location = new Point(9, 96);
            btnPrewittDiag.Name = "btnPrewittDiag";
            btnPrewittDiag.Size = new Size(94, 29);
            btnPrewittDiag.TabIndex = 2;
            btnPrewittDiag.Text = "Diagonal";
            btnPrewittDiag.UseVisualStyleBackColor = true;
            btnPrewittDiag.Click += btnPrewittDiag_Click;
            // 
            // btnPrewittAll
            // 
            btnPrewittAll.Location = new Point(9, 131);
            btnPrewittAll.Name = "btnPrewittAll";
            btnPrewittAll.Size = new Size(94, 29);
            btnPrewittAll.TabIndex = 3;
            btnPrewittAll.Text = "Combined";
            btnPrewittAll.UseVisualStyleBackColor = true;
            btnPrewittAll.Click += btnPrewittAll_Click;
            // 
            // gBoxSobelFilter
            // 
            gBoxSobelFilter.Controls.Add(btnSobelAll);
            gBoxSobelFilter.Controls.Add(btnSobelDiag);
            gBoxSobelFilter.Controls.Add(btnSobelH);
            gBoxSobelFilter.Controls.Add(btnSobelV);
            gBoxSobelFilter.Location = new Point(662, 65);
            gBoxSobelFilter.Name = "gBoxSobelFilter";
            gBoxSobelFilter.Size = new Size(126, 169);
            gBoxSobelFilter.TabIndex = 3;
            gBoxSobelFilter.TabStop = false;
            gBoxSobelFilter.Text = "Sobel Filter";
            // 
            // btnSobelV
            // 
            btnSobelV.Location = new Point(9, 26);
            btnSobelV.Name = "btnSobelV";
            btnSobelV.Size = new Size(94, 29);
            btnSobelV.TabIndex = 0;
            btnSobelV.Text = "Vertical";
            btnSobelV.UseVisualStyleBackColor = true;
            btnSobelV.Click += btnSobelV_Click;
            // 
            // btnSobelH
            // 
            btnSobelH.Location = new Point(6, 61);
            btnSobelH.Name = "btnSobelH";
            btnSobelH.Size = new Size(94, 29);
            btnSobelH.TabIndex = 1;
            btnSobelH.Text = "Horizontal";
            btnSobelH.UseVisualStyleBackColor = true;
            btnSobelH.Click += btnSobelH_Click;
            // 
            // btnSobelDiag
            // 
            btnSobelDiag.Location = new Point(6, 96);
            btnSobelDiag.Name = "btnSobelDiag";
            btnSobelDiag.Size = new Size(94, 29);
            btnSobelDiag.TabIndex = 2;
            btnSobelDiag.Text = "Diagonal";
            btnSobelDiag.UseVisualStyleBackColor = true;
            btnSobelDiag.Click += btnSobelDiag_Click;
            // 
            // btnSobelAll
            // 
            btnSobelAll.Location = new Point(6, 131);
            btnSobelAll.Name = "btnSobelAll";
            btnSobelAll.Size = new Size(94, 29);
            btnSobelAll.TabIndex = 3;
            btnSobelAll.Text = "Combined";
            btnSobelAll.UseVisualStyleBackColor = true;
            btnSobelAll.Click += btnSobelAll_Click;
            // 
            // gBoxLaplacianFilter
            // 
            gBoxLaplacianFilter.Controls.Add(btnLaplacianB);
            gBoxLaplacianFilter.Controls.Add(btnLaplacianA);
            gBoxLaplacianFilter.Location = new Point(543, 240);
            gBoxLaplacianFilter.Name = "gBoxLaplacianFilter";
            gBoxLaplacianFilter.Size = new Size(245, 67);
            gBoxLaplacianFilter.TabIndex = 4;
            gBoxLaplacianFilter.TabStop = false;
            gBoxLaplacianFilter.Text = "Laplacian Filter";
            // 
            // btnLaplacianA
            // 
            btnLaplacianA.Location = new Point(6, 26);
            btnLaplacianA.Name = "btnLaplacianA";
            btnLaplacianA.Size = new Size(94, 29);
            btnLaplacianA.TabIndex = 0;
            btnLaplacianA.Text = "Type1";
            btnLaplacianA.UseVisualStyleBackColor = true;
            btnLaplacianA.Click += btnLaplacianA_Click;
            // 
            // btnLaplacianB
            // 
            btnLaplacianB.Location = new Point(128, 26);
            btnLaplacianB.Name = "btnLaplacianB";
            btnLaplacianB.Size = new Size(94, 29);
            btnLaplacianB.TabIndex = 1;
            btnLaplacianB.Text = "Type2";
            btnLaplacianB.UseVisualStyleBackColor = true;
            btnLaplacianB.Click += btnLaplacianB_Click;
            // 
            // FormHW5
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(gBoxLaplacianFilter);
            Controls.Add(gBoxSobelFilter);
            Controls.Add(gBoxPreviewFilter);
            Controls.Add(btnLoad);
            Controls.Add(tableLayoutPanel1);
            Name = "FormHW5";
            Text = "Form1";
            tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picOriginal).EndInit();
            ((System.ComponentModel.ISupportInitialize)picResult).EndInit();
            gBoxPreviewFilter.ResumeLayout(false);
            gBoxSobelFilter.ResumeLayout(false);
            gBoxLaplacianFilter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private PictureBox picOriginal;
        private PictureBox picResult;
        private Button btnLoad;
        private GroupBox gBoxPreviewFilter;
        private Button btnPrewittDiag;
        private Button btnPrewittH;
        private Button btnPrewittV;
        private Button btnPrewittAll;
        private GroupBox gBoxSobelFilter;
        private Button btnSobelH;
        private Button btnSobelV;
        private Button btnSobelDiag;
        private Button btnSobelAll;
        private GroupBox gBoxLaplacianFilter;
        private Button btnLaplacianB;
        private Button btnLaplacianA;
    }
}
