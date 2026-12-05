namespace Tyuiu.KorovinMK.Sprint6.Task1.V15
{
    partial class FormMain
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
            buttonReferens_KMK = new Button();
            buttonExecute_KMK = new Button();
            pictureBoxFormula_KMK = new PictureBox();
            groupBoxData_KMK = new GroupBox();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            groupBoxStopValue_KMK = new GroupBox();
            groupBoxStartValue_KMK = new GroupBox();
            textBox3 = new TextBox();
            groupBoxCondition_KMK = new GroupBox();
            groupBoxDataAnsver_KMK = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula_KMK).BeginInit();
            groupBoxData_KMK.SuspendLayout();
            groupBoxStopValue_KMK.SuspendLayout();
            groupBoxStartValue_KMK.SuspendLayout();
            groupBoxCondition_KMK.SuspendLayout();
            SuspendLayout();
            // 
            // buttonReferens_KMK
            // 
            buttonReferens_KMK.BackColor = Color.IndianRed;
            buttonReferens_KMK.Location = new Point(321, 325);
            buttonReferens_KMK.Name = "buttonReferens_KMK";
            buttonReferens_KMK.Size = new Size(102, 60);
            buttonReferens_KMK.TabIndex = 0;
            buttonReferens_KMK.Text = "Справка";
            buttonReferens_KMK.UseVisualStyleBackColor = false;
            buttonReferens_KMK.Click += this.button1_Click;
            // 
            // buttonExecute_KMK
            // 
            buttonExecute_KMK.BackColor = Color.FromArgb(192, 0, 192);
            buttonExecute_KMK.Location = new Point(452, 325);
            buttonExecute_KMK.Name = "buttonExecute_KMK";
            buttonExecute_KMK.Size = new Size(96, 60);
            buttonExecute_KMK.TabIndex = 1;
            buttonExecute_KMK.Text = "Решить ";
            buttonExecute_KMK.UseVisualStyleBackColor = false;
            // 
            // pictureBoxFormula_KMK
            // 
            pictureBoxFormula_KMK.Location = new Point(37, 71);
            pictureBoxFormula_KMK.Name = "pictureBoxFormula_KMK";
            pictureBoxFormula_KMK.Size = new Size(491, 96);
            pictureBoxFormula_KMK.TabIndex = 2;
            pictureBoxFormula_KMK.TabStop = false;
            pictureBoxFormula_KMK.Click += this.pictureBoxFormula_KMK_Click;
            // 
            // groupBoxData_KMK
            // 
            groupBoxData_KMK.Controls.Add(groupBoxStartValue_KMK);
            groupBoxData_KMK.Controls.Add(groupBoxStopValue_KMK);
            groupBoxData_KMK.Location = new Point(31, 291);
            groupBoxData_KMK.Name = "groupBoxData_KMK";
            groupBoxData_KMK.Size = new Size(261, 100);
            groupBoxData_KMK.TabIndex = 4;
            groupBoxData_KMK.TabStop = false;
            groupBoxData_KMK.Text = "Ввод данных";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(0, 32);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(106, 23);
            textBox1.TabIndex = 0;
            textBox1.TextChanged += this.textBox1_TextChanged;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(0, 32);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(106, 23);
            textBox2.TabIndex = 1;
            // 
            // groupBoxStopValue_KMK
            // 
            groupBoxStopValue_KMK.Controls.Add(textBox2);
            groupBoxStopValue_KMK.Location = new Point(143, 31);
            groupBoxStopValue_KMK.Name = "groupBoxStopValue_KMK";
            groupBoxStopValue_KMK.Size = new Size(112, 61);
            groupBoxStopValue_KMK.TabIndex = 5;
            groupBoxStopValue_KMK.TabStop = false;
            groupBoxStopValue_KMK.Text = "Конец шага";
            // 
            // groupBoxStartValue_KMK
            // 
            groupBoxStartValue_KMK.Controls.Add(textBox1);
            groupBoxStartValue_KMK.Location = new Point(6, 31);
            groupBoxStartValue_KMK.Name = "groupBoxStartValue_KMK";
            groupBoxStartValue_KMK.Size = new Size(112, 61);
            groupBoxStartValue_KMK.TabIndex = 5;
            groupBoxStartValue_KMK.TabStop = false;
            groupBoxStartValue_KMK.Text = "Старт шага";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(31, 31);
            textBox3.Multiline = true;
            textBox3.Name = "textBox3";
            textBox3.ReadOnly = true;
            textBox3.Size = new Size(517, 254);
            textBox3.TabIndex = 5;
            textBox3.Text = "Протабулировать функцию на заданном диапазоне. Результат вывести в таблицу";
            textBox3.TextChanged += this.textBox3_TextChanged;
            // 
            // groupBoxCondition_KMK
            // 
            groupBoxCondition_KMK.Controls.Add(groupBoxDataAnsver_KMK);
            groupBoxCondition_KMK.Location = new Point(12, 12);
            groupBoxCondition_KMK.Name = "groupBoxCondition_KMK";
            groupBoxCondition_KMK.Size = new Size(764, 426);
            groupBoxCondition_KMK.TabIndex = 6;
            groupBoxCondition_KMK.TabStop = false;
            groupBoxCondition_KMK.Text = "Условие";
            groupBoxCondition_KMK.Enter += this.groupBoxCondition_KMK_Enter;
            // 
            // groupBoxDataAnsver_KMK
            // 
            groupBoxDataAnsver_KMK.Location = new Point(554, 0);
            groupBoxDataAnsver_KMK.Name = "groupBoxDataAnsver_KMK";
            groupBoxDataAnsver_KMK.Size = new Size(204, 273);
            groupBoxDataAnsver_KMK.TabIndex = 0;
            groupBoxDataAnsver_KMK.TabStop = false;
            groupBoxDataAnsver_KMK.Text = "Ввод данных";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonExecute_KMK);
            Controls.Add(groupBoxData_KMK);
            Controls.Add(buttonReferens_KMK);
            Controls.Add(pictureBoxFormula_KMK);
            Controls.Add(textBox3);
            Controls.Add(groupBoxCondition_KMK);
            Name = "FormMain";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula_KMK).EndInit();
            groupBoxData_KMK.ResumeLayout(false);
            groupBoxStopValue_KMK.ResumeLayout(false);
            groupBoxStopValue_KMK.PerformLayout();
            groupBoxStartValue_KMK.ResumeLayout(false);
            groupBoxStartValue_KMK.PerformLayout();
            groupBoxCondition_KMK.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonReferens_KMK;
        private Button buttonExecute_KMK;
        private PictureBox pictureBoxFormula_KMK;
        private GroupBox groupBoxData_KMK;
        private TextBox textBox2;
        private TextBox textBox1;
        private GroupBox groupBoxStartValue_KMK;
        private GroupBox groupBoxStopValue_KMK;
        private TextBox textBox3;
        private GroupBox groupBoxCondition_KMK;
        private GroupBox groupBoxDataAnsver_KMK;
    }
}
