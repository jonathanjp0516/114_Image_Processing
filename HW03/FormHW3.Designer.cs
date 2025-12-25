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
            GBSharpening = new GroupBox();
            btnSharpen7x7 = new Button();
            btnSharpen5x5 = new Button();
            btnSharpen3x3 = new Button();
            GBHBFilter = new GroupBox();
            btnRunBoost = new Button();
            btnBoostA30 = new Button();
            btnBoostA12 = new Button();
            txtBoostA = new TextBox();
            ((System.ComponentModel.ISupportInitialize)picOriginal).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picResult).BeginInit();
            GBLowPass.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            GBMedianFilter.SuspendLayout();
            GBAlphaTrim.SuspendLayout();
            GBSharpening.SuspendLayout();
            GBHBFilter.SuspendLayout();
            SuspendLayout();
            // 
            // picOriginal
            // 
            picOriginal.Location = new Point(3, 2);
            picOriginal.Margin = new Padding(3, 2, 3, 2);
            picOriginal.Name = "picOriginal";
            picOriginal.Size = new Size(449, 605);
            picOriginal.TabIndex = 0;
            picOriginal.TabStop = false;
            // 
            // picResult
            // 
            picResult.Location = new Point(458, 2);
            picResult.Margin = new Padding(3, 2, 3, 2);
            picResult.Name = "picResult";
            picResult.Size = new Size(449, 605);
            picResult.TabIndex = 1;
            picResult.TabStop = false;
            // 
            // GBLowPass
            // 
            GBLowPass.Controls.Add(btnLowPass);
            GBLowPass.Controls.Add(cmbMaskSize);
            GBLowPass.Location = new Point(926, 50);
            GBLowPass.Margin = new Padding(3, 2, 3, 2);
            GBLowPass.Name = "GBLowPass";
            GBLowPass.Padding = new Padding(3, 2, 3, 2);
            GBLowPass.Size = new Size(219, 56);
            GBLowPass.TabIndex = 2;
            GBLowPass.TabStop = false;
            GBLowPass.Text = "LowPass";
            // 
            // btnLowPass
            // 
            btnLowPass.Location = new Point(131, 20);
            btnLowPass.Margin = new Padding(3, 2, 3, 2);
            btnLowPass.Name = "btnLowPass";
            btnLowPass.Size = new Size(82, 22);
            btnLowPass.TabIndex = 1;
            btnLowPass.Text = "LowPass";
            btnLowPass.UseVisualStyleBackColor = true;
            btnLowPass.Click += btnLowpass_Click;
            // 
            // cmbMaskSize
            // 
            cmbMaskSize.FormattingEnabled = true;
            cmbMaskSize.Items.AddRange(new object[] { "3", "5", "7", "9", "21" });
            cmbMaskSize.Location = new Point(5, 20);
            cmbMaskSize.Margin = new Padding(3, 2, 3, 2);
            cmbMaskSize.Name = "cmbMaskSize";
            cmbMaskSize.Size = new Size(92, 23);
            cmbMaskSize.TabIndex = 0;
            cmbMaskSize.Text = "3";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(picOriginal, 0, 0);
            tableLayoutPanel1.Controls.Add(picResult, 1, 0);
            tableLayoutPanel1.Location = new Point(10, 9);
            tableLayoutPanel1.Margin = new Padding(3, 2, 3, 2);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(910, 609);
            tableLayoutPanel1.TabIndex = 3;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(926, 9);
            btnLoad.Margin = new Padding(3, 2, 3, 2);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(82, 22);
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
            GBMedianFilter.Location = new Point(927, 110);
            GBMedianFilter.Margin = new Padding(3, 2, 3, 2);
            GBMedianFilter.Name = "GBMedianFilter";
            GBMedianFilter.Padding = new Padding(3, 2, 3, 2);
            GBMedianFilter.Size = new Size(96, 104);
            GBMedianFilter.TabIndex = 5;
            GBMedianFilter.TabStop = false;
            GBMedianFilter.Text = "Median Filter";
            // 
            // btnMedian3x3
            // 
            btnMedian3x3.Location = new Point(5, 46);
            btnMedian3x3.Margin = new Padding(3, 2, 3, 2);
            btnMedian3x3.Name = "btnMedian3x3";
            btnMedian3x3.Size = new Size(82, 22);
            btnMedian3x3.TabIndex = 2;
            btnMedian3x3.Text = "Md 3*3";
            btnMedian3x3.UseVisualStyleBackColor = true;
            btnMedian3x3.Click += btnMedian3x3_Click;
            // 
            // btnMedian5x5
            // 
            btnMedian5x5.Location = new Point(5, 72);
            btnMedian5x5.Margin = new Padding(3, 2, 3, 2);
            btnMedian5x5.Name = "btnMedian5x5";
            btnMedian5x5.Size = new Size(82, 22);
            btnMedian5x5.TabIndex = 1;
            btnMedian5x5.Text = "Md5*5";
            btnMedian5x5.UseVisualStyleBackColor = true;
            btnMedian5x5.Click += btnMedian5x5_Click;
            // 
            // btnAddImpulseNoise
            // 
            btnAddImpulseNoise.Location = new Point(5, 20);
            btnAddImpulseNoise.Margin = new Padding(3, 2, 3, 2);
            btnAddImpulseNoise.Name = "btnAddImpulseNoise";
            btnAddImpulseNoise.Size = new Size(82, 22);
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
            GBAlphaTrim.Location = new Point(1028, 110);
            GBAlphaTrim.Margin = new Padding(3, 2, 3, 2);
            GBAlphaTrim.Name = "GBAlphaTrim";
            GBAlphaTrim.Padding = new Padding(3, 2, 3, 2);
            GBAlphaTrim.Size = new Size(117, 127);
            GBAlphaTrim.TabIndex = 6;
            GBAlphaTrim.TabStop = false;
            GBAlphaTrim.Text = "Alpha Trimmed";
            // 
            // btnAlphaT4
            // 
            btnAlphaT4.Location = new Point(5, 98);
            btnAlphaT4.Margin = new Padding(3, 2, 3, 2);
            btnAlphaT4.Name = "btnAlphaT4";
            btnAlphaT4.Size = new Size(82, 22);
            btnAlphaT4.TabIndex = 3;
            btnAlphaT4.Text = "AlphaT4";
            btnAlphaT4.UseVisualStyleBackColor = true;
            btnAlphaT4.Click += btnAlphaT4_Click;
            // 
            // btnAlphaT2
            // 
            btnAlphaT2.Location = new Point(5, 72);
            btnAlphaT2.Margin = new Padding(3, 2, 3, 2);
            btnAlphaT2.Name = "btnAlphaT2";
            btnAlphaT2.Size = new Size(82, 22);
            btnAlphaT2.TabIndex = 2;
            btnAlphaT2.Text = "AlphaT2";
            btnAlphaT2.UseVisualStyleBackColor = true;
            btnAlphaT2.Click += btnAlphaT2_Click;
            // 
            // btnAlphaT1
            // 
            btnAlphaT1.Location = new Point(5, 46);
            btnAlphaT1.Margin = new Padding(3, 2, 3, 2);
            btnAlphaT1.Name = "btnAlphaT1";
            btnAlphaT1.Size = new Size(82, 22);
            btnAlphaT1.TabIndex = 1;
            btnAlphaT1.Text = "AlphaT1";
            btnAlphaT1.UseVisualStyleBackColor = true;
            btnAlphaT1.Click += btnAlphaT1_Click;
            // 
            // btnAddMixedNoise
            // 
            btnAddMixedNoise.Location = new Point(5, 20);
            btnAddMixedNoise.Margin = new Padding(3, 2, 3, 2);
            btnAddMixedNoise.Name = "btnAddMixedNoise";
            btnAddMixedNoise.Size = new Size(82, 22);
            btnAddMixedNoise.TabIndex = 0;
            btnAddMixedNoise.Text = "MixNoise";
            btnAddMixedNoise.UseVisualStyleBackColor = true;
            btnAddMixedNoise.Click += btnAddMixedNoise_Click;
            // 
            // GBSharpening
            // 
            GBSharpening.Controls.Add(btnSharpen7x7);
            GBSharpening.Controls.Add(btnSharpen5x5);
            GBSharpening.Controls.Add(btnSharpen3x3);
            GBSharpening.Location = new Point(924, 242);
            GBSharpening.Name = "GBSharpening";
            GBSharpening.Size = new Size(100, 120);
            GBSharpening.TabIndex = 7;
            GBSharpening.TabStop = false;
            GBSharpening.Text = "Sharpening";
            // 
            // btnSharpen7x7
            // 
            btnSharpen7x7.Location = new Point(3, 80);
            btnSharpen7x7.Name = "btnSharpen7x7";
            btnSharpen7x7.Size = new Size(75, 23);
            btnSharpen7x7.TabIndex = 2;
            btnSharpen7x7.Text = "7x7";
            btnSharpen7x7.UseVisualStyleBackColor = true;
            btnSharpen7x7.Click += btnSharpen7x7_Click;
            // 
            // btnSharpen5x5
            // 
            btnSharpen5x5.Location = new Point(3, 51);
            btnSharpen5x5.Name = "btnSharpen5x5";
            btnSharpen5x5.Size = new Size(75, 23);
            btnSharpen5x5.TabIndex = 1;
            btnSharpen5x5.Text = "5x5";
            btnSharpen5x5.UseVisualStyleBackColor = true;
            btnSharpen5x5.Click += btnSharpen5x5_Click;
            // 
            // btnSharpen3x3
            // 
            btnSharpen3x3.Location = new Point(3, 22);
            btnSharpen3x3.Name = "btnSharpen3x3";
            btnSharpen3x3.Size = new Size(75, 23);
            btnSharpen3x3.TabIndex = 0;
            btnSharpen3x3.Text = "3x3";
            btnSharpen3x3.UseVisualStyleBackColor = true;
            btnSharpen3x3.Click += btnSharpen3x3_Click;
            // 
            // GBHBFilter
            // 
            GBHBFilter.Controls.Add(btnRunBoost);
            GBHBFilter.Controls.Add(btnBoostA30);
            GBHBFilter.Controls.Add(btnBoostA12);
            GBHBFilter.Controls.Add(txtBoostA);
            GBHBFilter.Location = new Point(1028, 242);
            GBHBFilter.Name = "GBHBFilter";
            GBHBFilter.Size = new Size(117, 142);
            GBHBFilter.TabIndex = 8;
            GBHBFilter.TabStop = false;
            GBHBFilter.Text = "High-boost Filter";
            // 
            // btnRunBoost
            // 
            btnRunBoost.Location = new Point(5, 109);
            btnRunBoost.Name = "btnRunBoost";
            btnRunBoost.Size = new Size(75, 23);
            btnRunBoost.TabIndex = 3;
            btnRunBoost.Text = "boost";
            btnRunBoost.UseVisualStyleBackColor = true;
            btnRunBoost.Click += btnRunBoost_Click;
            // 
            // btnBoostA30
            // 
            btnBoostA30.Location = new Point(6, 80);
            btnBoostA30.Name = "btnBoostA30";
            btnBoostA30.Size = new Size(75, 23);
            btnBoostA30.TabIndex = 2;
            btnBoostA30.Text = "A=3.0";
            btnBoostA30.UseVisualStyleBackColor = true;
            btnBoostA30.Click += btnBoostA30_Click;
            // 
            // btnBoostA12
            // 
            btnBoostA12.Location = new Point(6, 51);
            btnBoostA12.Name = "btnBoostA12";
            btnBoostA12.Size = new Size(75, 23);
            btnBoostA12.TabIndex = 1;
            btnBoostA12.Text = "A=1.2";
            btnBoostA12.UseVisualStyleBackColor = true;
            btnBoostA12.Click += btnBoostA12_Click;
            // 
            // txtBoostA
            // 
            txtBoostA.Location = new Point(6, 22);
            txtBoostA.Name = "txtBoostA";
            txtBoostA.Size = new Size(100, 23);
            txtBoostA.TabIndex = 0;
            txtBoostA.Text = "1.2";
            // 
            // FormHW3
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1157, 629);
            Controls.Add(GBHBFilter);
            Controls.Add(GBSharpening);
            Controls.Add(GBAlphaTrim);
            Controls.Add(GBMedianFilter);
            Controls.Add(btnLoad);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(GBLowPass);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FormHW3";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)picOriginal).EndInit();
            ((System.ComponentModel.ISupportInitialize)picResult).EndInit();
            GBLowPass.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            GBMedianFilter.ResumeLayout(false);
            GBAlphaTrim.ResumeLayout(false);
            GBSharpening.ResumeLayout(false);
            GBHBFilter.ResumeLayout(false);
            GBHBFilter.PerformLayout();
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
        private GroupBox GBSharpening;
        private Button btnSharpen7x7;
        private Button btnSharpen5x5;
        private Button btnSharpen3x3;
        private GroupBox GBHBFilter;
        private TextBox txtBoostA;
        private Button btnRunBoost;
        private Button btnBoostA30;
        private Button btnBoostA12;
    }
}
