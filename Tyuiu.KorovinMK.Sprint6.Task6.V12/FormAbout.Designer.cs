namespace Tyuiu.KorovinMK.Sprint6.Task6.V12
{
    partial class FormAbout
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
            pictureBoxAvatar_KMK = new PictureBox();
            textBoxInfo_KMK = new TextBox();
            buttonOk_KMK = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBoxAvatar_KMK).BeginInit();
            SuspendLayout();
            // 
            // pictureBoxAvatar_KMK
            // 
            pictureBoxAvatar_KMK.Location = new Point(27, 35);
            pictureBoxAvatar_KMK.Name = "pictureBoxAvatar_KMK";
            pictureBoxAvatar_KMK.Size = new Size(170, 217);
            pictureBoxAvatar_KMK.TabIndex = 0;
            pictureBoxAvatar_KMK.TabStop = false;
            // 
            // textBoxInfo_KMK
            // 
            textBoxInfo_KMK.Location = new Point(275, 49);
            textBoxInfo_KMK.Multiline = true;
            textBoxInfo_KMK.Name = "textBoxInfo_KMK";
            textBoxInfo_KMK.Size = new Size(399, 181);
            textBoxInfo_KMK.TabIndex = 1;
            // 
            // buttonOk_KMK
            // 
            buttonOk_KMK.Location = new Point(517, 283);
            buttonOk_KMK.Name = "buttonOk_KMK";
            buttonOk_KMK.Size = new Size(75, 23);
            buttonOk_KMK.TabIndex = 2;
            buttonOk_KMK.Text = "button1";
            buttonOk_KMK.UseVisualStyleBackColor = true;
            buttonOk_KMK.Click += buttonOk_KMK_Click;
            // 
            // FormAbout
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(729, 345);
            Controls.Add(buttonOk_KMK);
            Controls.Add(textBoxInfo_KMK);
            Controls.Add(pictureBoxAvatar_KMK);
            Name = "FormAbout";
            Text = "О программе";
            ((System.ComponentModel.ISupportInitialize)pictureBoxAvatar_KMK).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBoxAvatar_KMK;
        private TextBox textBoxInfo_KMK;
        private Button buttonOk_KMK;
    }
}