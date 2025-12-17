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
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)picOriginal).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picResult).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // picOriginal
            // 
            picOriginal.Location = new Point(3, 3);
            picOriginal.Name = "picOriginal";
            picOriginal.Size = new Size(296, 296);
            picOriginal.SizeMode = PictureBoxSizeMode.Zoom;
            picOriginal.TabIndex = 0;
            picOriginal.TabStop = false;
            // 
            // picResult
            // 
            picResult.Location = new Point(305, 3);
            picResult.Name = "picResult";
            picResult.Size = new Size(296, 296);
            picResult.SizeMode = PictureBoxSizeMode.Zoom;
            picResult.TabIndex = 1;
            picResult.TabStop = false;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(3, 32);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(96, 30);
            btnLoad.TabIndex = 2;
            btnLoad.Text = "Load";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // btnGlobalHE
            // 
            btnGlobalHE.Location = new Point(101, 4);
            btnGlobalHE.Name = "btnGlobalHE";
            btnGlobalHE.Size = new Size(96, 22);
            btnGlobalHE.TabIndex = 3;
            btnGlobalHE.Text = "GHE";
            btnGlobalHE.UseVisualStyleBackColor = true;
            btnGlobalHE.Click += btnGlobalHE_Click;
            // 
            // btnLocalHE
            // 
            btnLocalHE.Location = new Point(100, 32);
            btnLocalHE.Name = "btnLocalHE";
            btnLocalHE.Size = new Size(97, 23);
            btnLocalHE.TabIndex = 4;
            btnLocalHE.Text = "LHE";
            btnLocalHE.UseVisualStyleBackColor = true;
            btnLocalHE.Click += btnLocalHE_Click;
            // 
            // txtWindowSize
            // 
            txtWindowSize.Location = new Point(3, 3);
            txtWindowSize.Name = "txtWindowSize";
            txtWindowSize.Size = new Size(100, 23);
            txtWindowSize.TabIndex = 5;
            txtWindowSize.Text = "7";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(picOriginal, 0, 0);
            tableLayoutPanel1.Controls.Add(picResult, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Left;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(605, 450);
            tableLayoutPanel1.TabIndex = 6;
            // 
            // panel1
            // 
            panel1.Controls.Add(txtWindowSize);
            panel1.Controls.Add(btnLoad);
            panel1.Controls.Add(btnLocalHE);
            panel1.Controls.Add(btnGlobalHE);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(605, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(195, 100);
            panel1.TabIndex = 7;
            // 
            // FormHW2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Controls.Add(tableLayoutPanel1);
            Name = "FormHW2";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)picOriginal).EndInit();
            ((System.ComponentModel.ISupportInitialize)picResult).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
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
    }
}
