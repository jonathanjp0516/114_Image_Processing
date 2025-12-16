namespace HW1
{
    partial class FormHW1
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
            picResult = new PictureBox();
            picOriginal = new PictureBox();
            btnLoadSelf = new Button();
            btnLoadClassmate = new Button();
            txtM = new TextBox();
            txtK = new TextBox();
            picClassmate = new PictureBox();
            btnRunBlend = new Button();
            btnZoom = new Button();
            rbNearest = new CheckBox();
            label1 = new Label();
            label2 = new Label();
            btnResult = new Button();
            ((System.ComponentModel.ISupportInitialize)picResult).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picOriginal).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picClassmate).BeginInit();
            SuspendLayout();
            // 
            // picResult
            // 
            picResult.Location = new Point(545, 121);
            picResult.Name = "picResult";
            picResult.Size = new Size(256, 256);
            picResult.TabIndex = 0;
            picResult.TabStop = false;
            picResult.Click += picResult_Click;
            // 
            // picOriginal
            // 
            picOriginal.Location = new Point(21, 121);
            picOriginal.Name = "picOriginal";
            picOriginal.Size = new Size(256, 256);
            picOriginal.TabIndex = 1;
            picOriginal.TabStop = false;
            picOriginal.Click += picOriginal_Click;
            picOriginal.Paint += picOriginal_Paint;
            picOriginal.MouseDown += picOriginal_MouseDown;
            picOriginal.MouseMove += picOriginal_MouseMove;
            picOriginal.MouseUp += picOriginal_MouseUp;
            // 
            // btnLoadSelf
            // 
            btnLoadSelf.Location = new Point(395, 474);
            btnLoadSelf.Name = "btnLoadSelf";
            btnLoadSelf.Size = new Size(94, 29);
            btnLoadSelf.TabIndex = 2;
            btnLoadSelf.Text = "image01";
            btnLoadSelf.UseVisualStyleBackColor = true;
            btnLoadSelf.Click += btnLoadSelf_Click;
            // 
            // btnLoadClassmate
            // 
            btnLoadClassmate.Location = new Point(394, 509);
            btnLoadClassmate.Name = "btnLoadClassmate";
            btnLoadClassmate.Size = new Size(94, 29);
            btnLoadClassmate.TabIndex = 3;
            btnLoadClassmate.Text = "image02";
            btnLoadClassmate.UseVisualStyleBackColor = true;
            btnLoadClassmate.Click += btnLoadClassmate_Click;
            // 
            // txtM
            // 
            txtM.Location = new Point(363, 441);
            txtM.Name = "txtM";
            txtM.Size = new Size(125, 27);
            txtM.TabIndex = 4;
            // 
            // txtK
            // 
            txtK.Location = new Point(704, 441);
            txtK.Name = "txtK";
            txtK.Size = new Size(125, 27);
            txtK.TabIndex = 6;
            // 
            // picClassmate
            // 
            picClassmate.Location = new Point(283, 121);
            picClassmate.Name = "picClassmate";
            picClassmate.Size = new Size(256, 256);
            picClassmate.TabIndex = 7;
            picClassmate.TabStop = false;
            // 
            // btnRunBlend
            // 
            btnRunBlend.Location = new Point(395, 543);
            btnRunBlend.Name = "btnRunBlend";
            btnRunBlend.Size = new Size(94, 29);
            btnRunBlend.TabIndex = 8;
            btnRunBlend.Text = "blend";
            btnRunBlend.UseVisualStyleBackColor = true;
            btnRunBlend.Click += btnRunBlend_Click;
            // 
            // btnZoom
            // 
            btnZoom.Location = new Point(735, 504);
            btnZoom.Name = "btnZoom";
            btnZoom.Size = new Size(94, 29);
            btnZoom.TabIndex = 9;
            btnZoom.Text = "button1";
            btnZoom.UseVisualStyleBackColor = true;
            btnZoom.Click += btnZoom_Click;
            // 
            // rbNearest
            // 
            rbNearest.AutoSize = true;
            rbNearest.Location = new Point(728, 474);
            rbNearest.Name = "rbNearest";
            rbNearest.Size = new Size(101, 24);
            rbNearest.TabIndex = 10;
            rbNearest.Text = "checkBox1";
            rbNearest.UseVisualStyleBackColor = true;
            rbNearest.CheckedChanged += rbNearest_CheckedChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(363, 418);
            label1.Name = "label1";
            label1.Size = new Size(27, 20);
            label1.TabIndex = 11;
            label1.Text = "(1)";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(704, 418);
            label2.Name = "label2";
            label2.Size = new Size(27, 20);
            label2.TabIndex = 12;
            label2.Text = "(2)";
            // 
            // btnResult
            // 
            btnResult.Location = new Point(12, 543);
            btnResult.Name = "btnResult";
            btnResult.Size = new Size(234, 29);
            btnResult.TabIndex = 13;
            btnResult.Text = "點擊左下角一口氣看到大結局";
            btnResult.UseVisualStyleBackColor = true;
            btnResult.Click += btnResult_Click;
            // 
            // FormHW1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(920, 587);
            Controls.Add(btnResult);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(rbNearest);
            Controls.Add(btnZoom);
            Controls.Add(btnRunBlend);
            Controls.Add(picClassmate);
            Controls.Add(txtK);
            Controls.Add(txtM);
            Controls.Add(btnLoadClassmate);
            Controls.Add(btnLoadSelf);
            Controls.Add(picOriginal);
            Controls.Add(picResult);
            Name = "FormHW1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)picResult).EndInit();
            ((System.ComponentModel.ISupportInitialize)picOriginal).EndInit();
            ((System.ComponentModel.ISupportInitialize)picClassmate).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnRunBlend;
        private PictureBox picResult;
        private PictureBox picOriginal;
        private Button btnLoadSelf;
        private Button btnLoadClassmate;
        private TextBox txtM;
        private TextBox txtK;
        private PictureBox picClassmate;
        private Button btnZoom;
        private CheckBox rbNearest;
        private Label label1;
        private Label label2;
        private Button btnResult;
    }
}
