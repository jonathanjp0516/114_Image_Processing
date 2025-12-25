namespace HW03
{
    partial class FormHW3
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
            picOriginal = new PictureBox();
            picResult = new PictureBox();
            GBLowPass = new GroupBox();
            btnLowPass = new Button();
            cmbMaskSize = new ComboBox();
            tableLayoutPanel1 = new TableLayoutPanel();
            btnLoad = new Button();
            GBMedianFilter = new GroupBox();
            btnMedian3x3 = new Button();
            btnMedian5x5 = new Button();
            btnAddImpulseNoise = new Button();
            GBAlphaTrim = new GroupBox();
            btnAlphaT4 = new Button();
            btnAlphaT2 = new Button();
            btnAlphaT1 = new Button();
            btnAddMixedNoise = new Button();
            ((System.ComponentModel.ISupportInitialize)picOriginal).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picResult).BeginInit();
            GBLowPass.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            GBMedianFilter.SuspendLayout();
            GBAlphaTrim.SuspendLayout();
            SuspendLayout();
            // 
            // picOriginal
            // 
            picOriginal.Location = new Point(3, 3);
            picOriginal.Name = "picOriginal";
            picOriginal.Size = new Size(254, 420);
            picOriginal.TabIndex = 0;
            picOriginal.TabStop = false;
            // 
            // picResult
            // 
            picResult.Location = new Point(263, 3);
            picResult.Name = "picResult";
            picResult.Size = new Size(254, 420);
            picResult.TabIndex = 1;
            picResult.TabStop = false;
            // 
            // GBLowPass
            // 
            GBLowPass.Controls.Add(btnLowPass);
            GBLowPass.Controls.Add(cmbMaskSize);
            GBLowPass.Location = new Point(538, 70);
            GBLowPass.Name = "GBLowPass";
            GBLowPass.Size = new Size(250, 125);
            GBLowPass.TabIndex = 2;
            GBLowPass.TabStop = false;
            GBLowPass.Text = "LowPass";
            // 
            // btnLowPass
            // 
            btnLowPass.Location = new Point(150, 26);
            btnLowPass.Name = "btnLowPass";
            btnLowPass.Size = new Size(94, 29);
            btnLowPass.TabIndex = 1;
            btnLowPass.Text = "LowPass";
            btnLowPass.UseVisualStyleBackColor = true;
            btnLowPass.Click += btnLowpass_Click;
            // 
            // cmbMaskSize
            // 
            cmbMaskSize.FormattingEnabled = true;
            cmbMaskSize.Items.AddRange(new object[] { "3", "5", "7", "9", "21" });
            cmbMaskSize.Location = new Point(6, 26);
            cmbMaskSize.Name = "cmbMaskSize";
            cmbMaskSize.Size = new Size(104, 28);
            cmbMaskSize.TabIndex = 0;
            cmbMaskSize.Text = "3";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(picResult, 1, 0);
            tableLayoutPanel1.Controls.Add(picOriginal, 0, 0);
            tableLayoutPanel1.Location = new Point(12, 12);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(520, 426);
            tableLayoutPanel1.TabIndex = 3;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(538, 15);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(94, 29);
            btnLoad.TabIndex = 4;
            btnLoad.Text = "Load";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // GBMedianFilter
            // 
            GBMedianFilter.Controls.Add(btnMedian3x3);
            GBMedianFilter.Controls.Add(btnMedian5x5);
            GBMedianFilter.Controls.Add(btnAddImpulseNoise);
            GBMedianFilter.Location = new Point(538, 201);
            GBMedianFilter.Name = "GBMedianFilter";
            GBMedianFilter.Size = new Size(110, 138);
            GBMedianFilter.TabIndex = 5;
            GBMedianFilter.TabStop = false;
            GBMedianFilter.Text = "Median Filter";
            // 
            // btnMedian3x3
            // 
            btnMedian3x3.Location = new Point(6, 61);
            btnMedian3x3.Name = "btnMedian3x3";
            btnMedian3x3.Size = new Size(94, 29);
            btnMedian3x3.TabIndex = 2;
            btnMedian3x3.Text = "Md 3*3";
            btnMedian3x3.UseVisualStyleBackColor = true;
            btnMedian3x3.Click += btnMedian3x3_Click;
            // 
            // btnMedian5x5
            // 
            btnMedian5x5.Location = new Point(6, 96);
            btnMedian5x5.Name = "btnMedian5x5";
            btnMedian5x5.Size = new Size(94, 29);
            btnMedian5x5.TabIndex = 1;
            btnMedian5x5.Text = "Md5*5";
            btnMedian5x5.UseVisualStyleBackColor = true;
            btnMedian5x5.Click += btnMedian5x5_Click;
            // 
            // btnAddImpulseNoise
            // 
            btnAddImpulseNoise.Location = new Point(6, 26);
            btnAddImpulseNoise.Name = "btnAddImpulseNoise";
            btnAddImpulseNoise.Size = new Size(94, 29);
            btnAddImpulseNoise.TabIndex = 0;
            btnAddImpulseNoise.Text = "INoise";
            btnAddImpulseNoise.UseVisualStyleBackColor = true;
            btnAddImpulseNoise.Click += btnAddImpulseNoise_Click;
            // 
            // GBAlphaTrim
            // 
            GBAlphaTrim.Controls.Add(btnAlphaT4);
            GBAlphaTrim.Controls.Add(btnAlphaT2);
            GBAlphaTrim.Controls.Add(btnAlphaT1);
            GBAlphaTrim.Controls.Add(btnAddMixedNoise);
            GBAlphaTrim.Location = new Point(654, 201);
            GBAlphaTrim.Name = "GBAlphaTrim";
            GBAlphaTrim.Size = new Size(134, 169);
            GBAlphaTrim.TabIndex = 6;
            GBAlphaTrim.TabStop = false;
            GBAlphaTrim.Text = "Alpha Trimmed";
            // 
            // btnAlphaT4
            // 
            btnAlphaT4.Location = new Point(6, 131);
            btnAlphaT4.Name = "btnAlphaT4";
            btnAlphaT4.Size = new Size(94, 29);
            btnAlphaT4.TabIndex = 3;
            btnAlphaT4.Text = "AlphaT4";
            btnAlphaT4.UseVisualStyleBackColor = true;
            btnAlphaT4.Click += btnAlphaT4_Click;
            // 
            // btnAlphaT2
            // 
            btnAlphaT2.Location = new Point(6, 96);
            btnAlphaT2.Name = "btnAlphaT2";
            btnAlphaT2.Size = new Size(94, 29);
            btnAlphaT2.TabIndex = 2;
            btnAlphaT2.Text = "AlphaT2";
            btnAlphaT2.UseVisualStyleBackColor = true;
            btnAlphaT2.Click += btnAlphaT2_Click;
            // 
            // btnAlphaT1
            // 
            btnAlphaT1.Location = new Point(6, 61);
            btnAlphaT1.Name = "btnAlphaT1";
            btnAlphaT1.Size = new Size(94, 29);
            btnAlphaT1.TabIndex = 1;
            btnAlphaT1.Text = "AlphaT1";
            btnAlphaT1.UseVisualStyleBackColor = true;
            btnAlphaT1.Click += btnAlphaT1_Click;
            // 
            // btnAddMixedNoise
            // 
            btnAddMixedNoise.Location = new Point(6, 26);
            btnAddMixedNoise.Name = "btnAddMixedNoise";
            btnAddMixedNoise.Size = new Size(94, 29);
            btnAddMixedNoise.TabIndex = 0;
            btnAddMixedNoise.Text = "MixNoise";
            btnAddMixedNoise.UseVisualStyleBackColor = true;
            btnAddMixedNoise.Click += btnAddMixedNoise_Click;
            // 
            // FormHW3
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(GBAlphaTrim);
            Controls.Add(GBMedianFilter);
            Controls.Add(btnLoad);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(GBLowPass);
            Name = "FormHW3";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)picOriginal).EndInit();
            ((System.ComponentModel.ISupportInitialize)picResult).EndInit();
            GBLowPass.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            GBMedianFilter.ResumeLayout(false);
            GBAlphaTrim.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private PictureBox picOriginal;
        private PictureBox picResult;
        private GroupBox GBLowPass;
        private TableLayoutPanel tableLayoutPanel1;
        private Button btnLoad;
        private ComboBox cmbMaskSize;
        private Button btnLowPass;
        private GroupBox GBMedianFilter;
        private Button btnMedian3x3;
        private Button btnMedian5x5;
        private Button btnAddImpulseNoise;
        private GroupBox GBAlphaTrim;
        private Button btnAlphaT4;
        private Button btnAlphaT2;
        private Button btnAlphaT1;
        private Button btnAddMixedNoise;
    }
}
