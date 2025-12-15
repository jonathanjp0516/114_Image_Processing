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
            picResult.Location = new Point(368, 91);
            picResult.Margin = new Padding(3, 2, 3, 2);
            picResult.Name = "picResult";
            picResult.Size = new Size(168, 168);
            picResult.TabIndex = 0;
            picResult.TabStop = false;
            picResult.Click += picResult_Click;
            // 
            // picOriginal
            // 
            picOriginal.Location = new Point(18, 91);
            picOriginal.Margin = new Padding(3, 2, 3, 2);
            picOriginal.Name = "picOriginal";
            picOriginal.Size = new Size(168, 168);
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
            btnLoadSelf.Location = new Point(668, 237);
            btnLoadSelf.Margin = new Padding(3, 2, 3, 2);
            btnLoadSelf.Name = "btnLoadSelf";
            btnLoadSelf.Size = new Size(82, 22);
            btnLoadSelf.TabIndex = 2;
            btnLoadSelf.Text = "image01";
            btnLoadSelf.UseVisualStyleBackColor = true;
            btnLoadSelf.Click += btnLoadSelf_Click;
            // 
            // btnLoadClassmate
            // 
            btnLoadClassmate.Location = new Point(667, 263);
            btnLoadClassmate.Margin = new Padding(3, 2, 3, 2);
            btnLoadClassmate.Name = "btnLoadClassmate";
            btnLoadClassmate.Size = new Size(82, 22);
            btnLoadClassmate.TabIndex = 3;
            btnLoadClassmate.Text = "image02";
            btnLoadClassmate.UseVisualStyleBackColor = true;
            btnLoadClassmate.Click += btnLoadClassmate_Click;
            // 
            // txtM
            // 
            txtM.Location = new Point(640, 142);
            txtM.Margin = new Padding(3, 2, 3, 2);
            txtM.Name = "txtM";
            txtM.Size = new Size(110, 23);
            txtM.TabIndex = 4;
            // 
            // rbNearest
            // 
            rbNearest.AutoSize = true;
            rbNearest.Location = new Point(442, 362);
            rbNearest.Margin = new Padding(3, 2, 3, 2);
            rbNearest.Name = "rbNearest";
            rbNearest.Size = new Size(94, 19);
            rbNearest.TabIndex = 5;
            rbNearest.TabStop = true;
            rbNearest.Text = "radioButton1";
            rbNearest.UseVisualStyleBackColor = true;
            // 
            // txtK
            // 
            txtK.Location = new Point(640, 193);
            txtK.Margin = new Padding(3, 2, 3, 2);
            txtK.Name = "txtK";
            txtK.Size = new Size(110, 23);
            txtK.TabIndex = 6;
            // 
            // picClassmate
            // 
            picClassmate.Location = new Point(192, 91);
            picClassmate.Margin = new Padding(3, 2, 3, 2);
            picClassmate.Name = "picClassmate";
            picClassmate.Size = new Size(168, 168);
            picClassmate.TabIndex = 7;
            picClassmate.TabStop = false;
            // 
            // btnRunBlend
            // 
            btnRunBlend.Location = new Point(668, 289);
            btnRunBlend.Margin = new Padding(3, 2, 3, 2);
            btnRunBlend.Name = "btnRunBlend";
            btnRunBlend.Size = new Size(82, 22);
            btnRunBlend.TabIndex = 8;
            btnRunBlend.Text = "blend";
            btnRunBlend.UseVisualStyleBackColor = true;
            btnRunBlend.Click += btnRunBlend_Click;
            // 
            // btnZoom
            // 
            btnZoom.Location = new Point(668, 359);
            btnZoom.Margin = new Padding(3, 2, 3, 2);
            btnZoom.Name = "btnZoom";
            btnZoom.Size = new Size(82, 22);
            btnZoom.TabIndex = 9;
            btnZoom.Text = "button1";
            btnZoom.UseVisualStyleBackColor = true;
            btnZoom.Click += btnZoom_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(805, 440);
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
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form1";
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
        private RadioButton rbNearest;
        private TextBox txtK;
        private PictureBox picClassmate;
        private Button btnZoom;
    }
}
