namespace Tyuiu.GaitovaAA.Sprint7.Project.V5
{
    partial class FormAbout_GAA
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAbout_GAA));
            pictureBoxLogoAbout_GAA = new PictureBox();
            textBoxInfoAbout_GAA = new TextBox();
            buttonCloseAbout_GAA = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogoAbout_GAA).BeginInit();
            SuspendLayout();
            // 
            // pictureBoxLogoAbout_GAA
            // 
            pictureBoxLogoAbout_GAA.Image = (Image)resources.GetObject("pictureBoxLogoAbout_GAA.Image");
            pictureBoxLogoAbout_GAA.Location = new Point(12, 12);
            pictureBoxLogoAbout_GAA.Name = "pictureBoxLogoAbout_GAA";
            pictureBoxLogoAbout_GAA.Size = new Size(165, 209);
            pictureBoxLogoAbout_GAA.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxLogoAbout_GAA.TabIndex = 0;
            pictureBoxLogoAbout_GAA.TabStop = false;
            // 
            // textBoxInfoAbout_GAA
            // 
            textBoxInfoAbout_GAA.BorderStyle = BorderStyle.None;
            textBoxInfoAbout_GAA.Location = new Point(196, 49);
            textBoxInfoAbout_GAA.Multiline = true;
            textBoxInfoAbout_GAA.Name = "textBoxInfoAbout_GAA";
            textBoxInfoAbout_GAA.ReadOnly = true;
            textBoxInfoAbout_GAA.Size = new Size(294, 92);
            textBoxInfoAbout_GAA.TabIndex = 1;
            textBoxInfoAbout_GAA.Text = "Приложение: «Оптовая база» (Вариант 5) \nРазработчик: Гаитова А. А.\n Учебное заведение: ТИУ (Спринт 7)";
            // 
            // buttonCloseAbout_GAA
            // 
            buttonCloseAbout_GAA.BackColor = Color.FromArgb(214, 230, 242);
            buttonCloseAbout_GAA.FlatStyle = FlatStyle.Flat;
            buttonCloseAbout_GAA.Location = new Point(396, 192);
            buttonCloseAbout_GAA.Name = "buttonCloseAbout_GAA";
            buttonCloseAbout_GAA.Size = new Size(94, 29);
            buttonCloseAbout_GAA.TabIndex = 2;
            buttonCloseAbout_GAA.Text = "ОК";
            buttonCloseAbout_GAA.UseVisualStyleBackColor = false;
            // 
            // FormAbout_GAA
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(502, 233);
            Controls.Add(buttonCloseAbout_GAA);
            Controls.Add(textBoxInfoAbout_GAA);
            Controls.Add(pictureBoxLogoAbout_GAA);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormAbout_GAA";
            StartPosition = FormStartPosition.CenterParent;
            Text = "О программе | Оптовая база";
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogoAbout_GAA).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBoxLogoAbout_GAA;
        private TextBox textBoxInfoAbout_GAA;
        private Button buttonCloseAbout_GAA;
    }
}