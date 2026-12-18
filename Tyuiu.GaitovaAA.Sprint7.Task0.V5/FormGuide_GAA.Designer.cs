namespace Tyuiu.GaitovaAA.Sprint7.Project.V5
{
    partial class FormGuide_GAA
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormGuide_GAA));
            textBoxContentGuide_GAA = new TextBox();
            buttonCloseGuide_GAA = new Button();
            SuspendLayout();
            // 
            // textBoxContentGuide_GAA
            // 
            textBoxContentGuide_GAA.BackColor = Color.White;
            textBoxContentGuide_GAA.Location = new Point(-3, 1);
            textBoxContentGuide_GAA.Multiline = true;
            textBoxContentGuide_GAA.Name = "textBoxContentGuide_GAA";
            textBoxContentGuide_GAA.ReadOnly = true;
            textBoxContentGuide_GAA.Size = new Size(529, 471);
            textBoxContentGuide_GAA.TabIndex = 0;
            textBoxContentGuide_GAA.Text = resources.GetString("textBoxContentGuide_GAA.Text");
            // 
            // buttonCloseGuide_GAA
            // 
            buttonCloseGuide_GAA.BackColor = Color.FromArgb(222, 237, 230);
            buttonCloseGuide_GAA.FlatStyle = FlatStyle.Flat;
            buttonCloseGuide_GAA.Location = new Point(532, 402);
            buttonCloseGuide_GAA.Name = "buttonCloseGuide_GAA";
            buttonCloseGuide_GAA.Size = new Size(94, 59);
            buttonCloseGuide_GAA.TabIndex = 1;
            buttonCloseGuide_GAA.Text = "Понятно";
            buttonCloseGuide_GAA.UseVisualStyleBackColor = false;
            // 
            // FormGuide_GAA
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(632, 473);
            Controls.Add(buttonCloseGuide_GAA);
            Controls.Add(textBoxContentGuide_GAA);
            Name = "FormGuide_GAA";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Руководство пользователя | Оптовая база";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxContentGuide_GAA;
        private Button buttonCloseGuide_GAA;
    }
}