namespace HW1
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
            picResult = new PictureBox();
            picOriginal = new PictureBox();
            btnLoadSelf = new Button();
            btnLoadClassmate = new Button();
            txtM = new TextBox();
            rbNearest = new RadioButton();
            txtK = new TextBox();
            picClassmate = new PictureBox();
            btnRunBlend = new Button();
            btnZoom = new Button();
            ((System.ComponentModel.ISupportInitialize)picResult).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picOriginal).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picClassmate).BeginInit();
            SuspendLayout();
            // 
            // picResult
            // 
            picResult.Location = new Point(421, 121);
            picResult.Name = "picResult";
            picResult.Size = new Size(192, 224);
            picResult.TabIndex = 0;
            picResult.TabStop = false;
            picResult.Click += picResult_Click;
            // 
            // picOriginal
            // 
            picOriginal.Location = new Point(21, 121);
            picOriginal.Name = "picOriginal";
            picOriginal.Size = new Size(192, 224);
            picOriginal.TabIndex = 1;
            picOriginal.TabStop = false;
            picOriginal.Click += picOriginal_Click;
            // 
            // btnLoadSelf
            // 
            btnLoadSelf.Location = new Point(665, 244);
            btnLoadSelf.Name = "btnLoadSelf";
            btnLoadSelf.Size = new Size(94, 29);
            btnLoadSelf.TabIndex = 2;
            btnLoadSelf.Text = "image01";
            btnLoadSelf.UseVisualStyleBackColor = true;
            btnLoadSelf.Click += btnLoadSelf_Click;
            // 
            // btnLoadClassmate
            // 
            btnLoadClassmate.Location = new Point(665, 279);
            btnLoadClassmate.Name = "btnLoadClassmate";
            btnLoadClassmate.Size = new Size(94, 29);
            btnLoadClassmate.TabIndex = 3;
            btnLoadClassmate.Text = "image02";
            btnLoadClassmate.UseVisualStyleBackColor = true;
            btnLoadClassmate.Click += btnLoadClassmate_Click;
            // 
            // txtM
            // 
            txtM.Location = new Point(634, 85);
            txtM.Name = "txtM";
            txtM.Size = new Size(125, 27);
            txtM.TabIndex = 4;
            // 
            // rbNearest
            // 
            rbNearest.AutoSize = true;
            rbNearest.Location = new Point(495, 380);
            rbNearest.Name = "rbNearest";
            rbNearest.Size = new Size(117, 24);
            rbNearest.TabIndex = 5;
            rbNearest.TabStop = true;
            rbNearest.Text = "radioButton1";
            rbNearest.UseVisualStyleBackColor = true;
            // 
            // txtK
            // 
            txtK.Location = new Point(634, 153);
            txtK.Name = "txtK";
            txtK.Size = new Size(125, 27);
            txtK.TabIndex = 6;
            // 
            // picClassmate
            // 
            picClassmate.Location = new Point(219, 121);
            picClassmate.Name = "picClassmate";
            picClassmate.Size = new Size(192, 224);
            picClassmate.TabIndex = 7;
            picClassmate.TabStop = false;
            // 
            // btnRunBlend
            // 
            btnRunBlend.Location = new Point(665, 327);
            btnRunBlend.Name = "btnRunBlend";
            btnRunBlend.Size = new Size(94, 29);
            btnRunBlend.TabIndex = 8;
            btnRunBlend.Text = "blend";
            btnRunBlend.UseVisualStyleBackColor = true;
            btnRunBlend.Click += btnRunBlend_Click;
            // 
            // btnZoom
            // 
            btnZoom.Location = new Point(618, 379);
            btnZoom.Name = "btnZoom";
            btnZoom.Size = new Size(94, 29);
            btnZoom.TabIndex = 9;
            btnZoom.Text = "button1";
            btnZoom.UseVisualStyleBackColor = true;
            btnZoom.Click += btnZoom_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 451);
            Controls.Add(btnZoom);
            Controls.Add(btnRunBlend);
            Controls.Add(picClassmate);
            Controls.Add(txtK);
            Controls.Add(rbNearest);
            Controls.Add(txtM);
            Controls.Add(btnLoadClassmate);
            Controls.Add(btnLoadSelf);
            Controls.Add(picOriginal);
            Controls.Add(picResult);
            Name = "Form1";
            Text = "Form1";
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
        private RadioButton rbNearest;
        private TextBox txtK;
        private PictureBox picClassmate;
        private Button btnZoom;
    }
}
