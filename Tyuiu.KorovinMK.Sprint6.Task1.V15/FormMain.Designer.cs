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
            buttonHelp_KMK = new Button();
            buttonExecute_KMK = new Button();
            pictureBoxFormula_KMK = new PictureBox();
            groupBoxData_KMK = new GroupBox();
            groupBoxStartValue_KMK = new GroupBox();
            textBoxStartValue_KMK = new TextBox();
            groupBoxStopValue_KMK = new GroupBox();
            textBoxStopValue_KMK = new TextBox();
            textBoxCondition_KMK = new TextBox();
            groupBoxCondition_KMK = new GroupBox();
            groupBoxDataAnsver_KMK = new GroupBox();
            textBoxResult_KMK = new TextBox();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula_KMK).BeginInit();
            groupBoxData_KMK.SuspendLayout();
            groupBoxStartValue_KMK.SuspendLayout();
            groupBoxStopValue_KMK.SuspendLayout();
            groupBoxCondition_KMK.SuspendLayout();
            groupBoxDataAnsver_KMK.SuspendLayout();
            SuspendLayout();
            // 
            // buttonHelp_KMK
            // 
            buttonHelp_KMK.BackColor = Color.IndianRed;
            buttonHelp_KMK.Location = new Point(321, 325);
            buttonHelp_KMK.Name = "buttonHelp_KMK";
            buttonHelp_KMK.Size = new Size(102, 60);
            buttonHelp_KMK.TabIndex = 0;
            buttonHelp_KMK.Text = "Справка";
            buttonHelp_KMK.UseVisualStyleBackColor = false;
            buttonHelp_KMK.Click += buttonHelp_KMK_Click;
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
            buttonExecute_KMK.Click += buttonExecute_KMK_Click;
            // 
            // pictureBoxFormula_KMK
            // 
            pictureBoxFormula_KMK.Image = Properties.Resources.Снимок_экрана_2026_12_06_142418;
            pictureBoxFormula_KMK.Location = new Point(37, 71);
            pictureBoxFormula_KMK.Name = "pictureBoxFormula_KMK";
            pictureBoxFormula_KMK.Size = new Size(325, 44);
            pictureBoxFormula_KMK.TabIndex = 2;
            pictureBoxFormula_KMK.TabStop = false;
            pictureBoxFormula_KMK.Click += pictureBoxFormula_KMK_Click;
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
            // groupBoxStartValue_KMK
            // 
            groupBoxStartValue_KMK.Controls.Add(textBoxStartValue_KMK);
            groupBoxStartValue_KMK.Location = new Point(6, 31);
            groupBoxStartValue_KMK.Name = "groupBoxStartValue_KMK";
            groupBoxStartValue_KMK.Size = new Size(112, 61);
            groupBoxStartValue_KMK.TabIndex = 5;
            groupBoxStartValue_KMK.TabStop = false;
            groupBoxStartValue_KMK.Text = "Старт шага";
            // 
            // textBoxStartValue_KMK
            // 
            textBoxStartValue_KMK.Location = new Point(0, 32);
            textBoxStartValue_KMK.Name = "textBoxStartValue_KMK";
            textBoxStartValue_KMK.Size = new Size(106, 23);
            textBoxStartValue_KMK.TabIndex = 0;
            textBoxStartValue_KMK.TextChanged += textBoxStartValue_KMK_TextChanged;
            // 
            // groupBoxStopValue_KMK
            // 
            groupBoxStopValue_KMK.Controls.Add(textBoxStopValue_KMK);
            groupBoxStopValue_KMK.Location = new Point(143, 31);
            groupBoxStopValue_KMK.Name = "groupBoxStopValue_KMK";
            groupBoxStopValue_KMK.Size = new Size(112, 61);
            groupBoxStopValue_KMK.TabIndex = 5;
            groupBoxStopValue_KMK.TabStop = false;
            groupBoxStopValue_KMK.Text = "Конец шага";
            // 
            // textBoxStopValue_KMK
            // 
            textBoxStopValue_KMK.Location = new Point(0, 32);
            textBoxStopValue_KMK.Name = "textBoxStopValue_KMK";
            textBoxStopValue_KMK.Size = new Size(106, 23);
            textBoxStopValue_KMK.TabIndex = 1;
            textBoxStopValue_KMK.TextChanged += textBoxStopValue_KMK_TextChanged;
            // 
            // textBoxCondition_KMK
            // 
            textBoxCondition_KMK.Location = new Point(31, 31);
            textBoxCondition_KMK.Multiline = true;
            textBoxCondition_KMK.Name = "textBoxCondition_KMK";
            textBoxCondition_KMK.ReadOnly = true;
            textBoxCondition_KMK.Size = new Size(507, 254);
            textBoxCondition_KMK.TabIndex = 5;
            textBoxCondition_KMK.Text = "Протабулировать функцию на заданном диапазоне. Результат вывести в таблицу";
            textBoxCondition_KMK.TextChanged += textBoxCondition_KMK_TextChanged;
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
            groupBoxCondition_KMK.Enter += groupBoxCondition_KMK_Enter;
            // 
            // groupBoxDataAnsver_KMK
            // 
            groupBoxDataAnsver_KMK.Controls.Add(textBoxResult_KMK);
            groupBoxDataAnsver_KMK.Location = new Point(532, 0);
            groupBoxDataAnsver_KMK.Name = "groupBoxDataAnsver_KMK";
            groupBoxDataAnsver_KMK.Size = new Size(226, 273);
            groupBoxDataAnsver_KMK.TabIndex = 0;
            groupBoxDataAnsver_KMK.TabStop = false;
            groupBoxDataAnsver_KMK.Text = "Ввод данных";
            // 
            // textBoxResult_KMK
            // 
            textBoxResult_KMK.Font = new Font("Consolas", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBoxResult_KMK.Location = new Point(6, 22);
            textBoxResult_KMK.Multiline = true;
            textBoxResult_KMK.Name = "textBoxResult_KMK";
            textBoxResult_KMK.Size = new Size(214, 245);
            textBoxResult_KMK.TabIndex = 0;
            textBoxResult_KMK.TextChanged += textBoxResult_KMK_TextChanged;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonExecute_KMK);
            Controls.Add(groupBoxData_KMK);
            Controls.Add(buttonHelp_KMK);
            Controls.Add(pictureBoxFormula_KMK);
            Controls.Add(textBoxCondition_KMK);
            Controls.Add(groupBoxCondition_KMK);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 1 | Вариант 15 | Коровин.М.К.";
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula_KMK).EndInit();
            groupBoxData_KMK.ResumeLayout(false);
            groupBoxStartValue_KMK.ResumeLayout(false);
            groupBoxStartValue_KMK.PerformLayout();
            groupBoxStopValue_KMK.ResumeLayout(false);
            groupBoxStopValue_KMK.PerformLayout();
            groupBoxCondition_KMK.ResumeLayout(false);
            groupBoxDataAnsver_KMK.ResumeLayout(false);
            groupBoxDataAnsver_KMK.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonHelp_KMK;
        private Button buttonExecute_KMK;
        private PictureBox pictureBoxFormula_KMK;
        private GroupBox groupBoxData_KMK;
        private TextBox textBoxStopValue_KMK;
        private TextBox textBoxStartValue_KMK;
        private GroupBox groupBoxStartValue_KMK;
        private GroupBox groupBoxStopValue_KMK;
        private TextBox textBoxCondition_KMK;
        private GroupBox groupBoxCondition_KMK;
        private GroupBox groupBoxDataAnsver_KMK;
        private TextBox textBoxResult_KMK;
    }
}
