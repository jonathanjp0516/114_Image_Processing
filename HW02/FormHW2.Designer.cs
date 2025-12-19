namespace HW02
{
    partial class FormHW2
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
            btnGlobalHE = new Button();
            btnLocalHE = new Button();
            txtWindowSize = new TextBox();
            tableLayoutPanel1 = new TableLayoutPanel();
            picBK = new PictureBox();
            panel1 = new Panel();
            btnToGreyScale = new Button();
            btnSave = new Button();
            ((System.ComponentModel.ISupportInitialize)picOriginal).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picResult).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picBK).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // picOriginal
            // 
            picOriginal.Location = new Point(3, 4);
            picOriginal.Margin = new Padding(3, 4, 3, 4);
            picOriginal.Name = "picOriginal";
            picOriginal.Size = new Size(408, 395);
            picOriginal.SizeMode = PictureBoxSizeMode.Zoom;
            picOriginal.TabIndex = 0;
            picOriginal.TabStop = false;
            // 
            // picResult
            // 
            picResult.Location = new Point(831, 4);
            picResult.Margin = new Padding(3, 4, 3, 4);
            picResult.Name = "picResult";
            picResult.Size = new Size(408, 405);
            picResult.SizeMode = PictureBoxSizeMode.Zoom;
            picResult.TabIndex = 1;
            picResult.TabStop = false;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(3, 43);
            btnLoad.Margin = new Padding(3, 4, 3, 4);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(110, 40);
            btnLoad.TabIndex = 2;
            btnLoad.Text = "Load";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // btnGlobalHE
            // 
            btnGlobalHE.Location = new Point(3, 126);
            btnGlobalHE.Margin = new Padding(3, 4, 3, 4);
            btnGlobalHE.Name = "btnGlobalHE";
            btnGlobalHE.Size = new Size(110, 29);
            btnGlobalHE.TabIndex = 3;
            btnGlobalHE.Text = "GHE";
            btnGlobalHE.UseVisualStyleBackColor = true;
            btnGlobalHE.Click += btnGlobalHE_Click;
            // 
            // btnLocalHE
            // 
            btnLocalHE.Location = new Point(3, 173);
            btnLocalHE.Margin = new Padding(3, 4, 3, 4);
            btnLocalHE.Name = "btnLocalHE";
            btnLocalHE.Size = new Size(111, 31);
            btnLocalHE.TabIndex = 4;
            btnLocalHE.Text = "LHE";
            btnLocalHE.UseVisualStyleBackColor = true;
            btnLocalHE.Click += btnLocalHE_Click;
            // 
            // txtWindowSize
            // 
            txtWindowSize.Location = new Point(3, 4);
            txtWindowSize.Margin = new Padding(3, 4, 3, 4);
            txtWindowSize.Name = "txtWindowSize";
            txtWindowSize.Size = new Size(114, 27);
            txtWindowSize.TabIndex = 5;
            txtWindowSize.Text = "7";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.Controls.Add(picResult, 2, 0);
            tableLayoutPanel1.Controls.Add(picBK, 1, 0);
            tableLayoutPanel1.Controls.Add(picOriginal, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Left;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(1242, 801);
            tableLayoutPanel1.TabIndex = 6;
            // 
            // picBK
            // 
            picBK.Location = new Point(417, 3);
            picBK.Name = "picBK";
            picBK.Size = new Size(408, 396);
            picBK.TabIndex = 2;
            picBK.TabStop = false;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnSave);
            panel1.Controls.Add(btnToGreyScale);
            panel1.Controls.Add(txtWindowSize);
            panel1.Controls.Add(btnLoad);
            panel1.Controls.Add(btnLocalHE);
            panel1.Controls.Add(btnGlobalHE);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(1242, 0);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(334, 409);
            panel1.TabIndex = 7;
            // 
            // btnToGreyScale
            // 
            btnToGreyScale.Location = new Point(6, 90);
            btnToGreyScale.Name = "btnToGreyScale";
            btnToGreyScale.Size = new Size(94, 29);
            btnToGreyScale.TabIndex = 6;
            btnToGreyScale.Text = "Greyscale";
            btnToGreyScale.UseVisualStyleBackColor = true;
            btnToGreyScale.Click += btnToGreyScale_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(6, 211);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 29);
            btnSave.TabIndex = 7;
            btnSave.Text = "save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // FormHW2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1576, 801);
            Controls.Add(panel1);
            Controls.Add(tableLayoutPanel1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FormHW2";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)picOriginal).EndInit();
            ((System.ComponentModel.ISupportInitialize)picResult).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picBK).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox picOriginal;
        private PictureBox picResult;
        private Button btnLoad;
        private Button btnGlobalHE;
        private Button btnLocalHE;
        private TextBox txtWindowSize;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel1;
        private PictureBox picBK;
        private Button btnToGreyScale;
        private Button btnSave;
    }
}
