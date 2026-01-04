namespace HW06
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
            picOriginal = new PictureBox();
            picResult = new PictureBox();
            btnLoad = new Button();
            btnDCT = new Button();
            btnWavelet = new Button();
            ((System.ComponentModel.ISupportInitialize)picOriginal).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picResult).BeginInit();
            SuspendLayout();
            // 
            // picOriginal
            // 
            picOriginal.Location = new Point(21, 32);
            picOriginal.Name = "picOriginal";
            picOriginal.Size = new Size(244, 253);
            picOriginal.TabIndex = 0;
            picOriginal.TabStop = false;
            // 
            // picResult
            // 
            picResult.Location = new Point(271, 32);
            picResult.Name = "picResult";
            picResult.Size = new Size(261, 253);
            picResult.TabIndex = 1;
            picResult.TabStop = false;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(576, 45);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(75, 23);
            btnLoad.TabIndex = 2;
            btnLoad.Text = "Load";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // btnDCT
            // 
            btnDCT.Location = new Point(577, 103);
            btnDCT.Name = "btnDCT";
            btnDCT.Size = new Size(75, 23);
            btnDCT.TabIndex = 3;
            btnDCT.Text = "DCT";
            btnDCT.UseVisualStyleBackColor = true;
            btnDCT.Click += btnDCT_Click;
            // 
            // btnWavelet
            // 
            btnWavelet.Location = new Point(577, 150);
            btnWavelet.Name = "btnWavelet";
            btnWavelet.Size = new Size(75, 23);
            btnWavelet.TabIndex = 4;
            btnWavelet.Text = "Wavelet";
            btnWavelet.UseVisualStyleBackColor = true;
            btnWavelet.Click += btnWavelet_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnWavelet);
            Controls.Add(btnDCT);
            Controls.Add(btnLoad);
            Controls.Add(picResult);
            Controls.Add(picOriginal);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)picOriginal).EndInit();
            ((System.ComponentModel.ISupportInitialize)picResult).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox picOriginal;
        private PictureBox picResult;
        private Button btnLoad;
        private Button btnDCT;
        private Button btnWavelet;
    }
}
