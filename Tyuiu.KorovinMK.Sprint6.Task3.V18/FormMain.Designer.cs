namespace Tyuiu.KorovinMK.Sprint6.Task3.V18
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
            dataGridViewMatrixAnswer_KMK = new DataGridView();
            groupBoxCondition_KMK = new GroupBox();
            dataGridViewMatrix_KMK = new DataGridView();
            textBoxCndition_KMK = new TextBox();
            buttonExecute_KMK = new Button();
            groupBoxOutputData_KMK = new GroupBox();
            buttonHelp_KMK = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrixAnswer_KMK).BeginInit();
            groupBoxCondition_KMK.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrix_KMK).BeginInit();
            groupBoxOutputData_KMK.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewMatrixAnswer_KMK
            // 
            dataGridViewMatrixAnswer_KMK.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewMatrixAnswer_KMK.ColumnHeadersVisible = false;
            dataGridViewMatrixAnswer_KMK.Location = new Point(17, 26);
            dataGridViewMatrixAnswer_KMK.Name = "dataGridViewMatrixAnswer_KMK";
            dataGridViewMatrixAnswer_KMK.RowHeadersVisible = false;
            dataGridViewMatrixAnswer_KMK.Size = new Size(196, 197);
            dataGridViewMatrixAnswer_KMK.TabIndex = 0;
            dataGridViewMatrixAnswer_KMK.CellContentClick += dataGridView1_CellContentClick;
            // 
            // groupBoxCondition_KMK
            // 
            groupBoxCondition_KMK.Controls.Add(dataGridViewMatrix_KMK);
            groupBoxCondition_KMK.Controls.Add(textBoxCndition_KMK);
            groupBoxCondition_KMK.Location = new Point(12, 23);
            groupBoxCondition_KMK.Name = "groupBoxCondition_KMK";
            groupBoxCondition_KMK.Size = new Size(519, 302);
            groupBoxCondition_KMK.TabIndex = 1;
            groupBoxCondition_KMK.TabStop = false;
            groupBoxCondition_KMK.Text = "Условие";
            // 
            // dataGridViewMatrix_KMK
            // 
            dataGridViewMatrix_KMK.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewMatrix_KMK.ColumnHeadersVisible = false;
            dataGridViewMatrix_KMK.Location = new Point(295, 22);
            dataGridViewMatrix_KMK.Name = "dataGridViewMatrix_KMK";
            dataGridViewMatrix_KMK.RowHeadersVisible = false;
            dataGridViewMatrix_KMK.Size = new Size(218, 201);
            dataGridViewMatrix_KMK.TabIndex = 2;
            dataGridViewMatrix_KMK.CellContentClick += dataGridViewMatrix_KMK_CellContentClick;
            // 
            // textBoxCndition_KMK
            // 
            textBoxCndition_KMK.Location = new Point(6, 22);
            textBoxCndition_KMK.Multiline = true;
            textBoxCndition_KMK.Name = "textBoxCndition_KMK";
            textBoxCndition_KMK.Size = new Size(272, 201);
            textBoxCndition_KMK.TabIndex = 1;
            textBoxCndition_KMK.Text = "Дан массив 5 на 5 элементов. Заменить четные значения в четвертой строке на 0.\r\n\r\n-19 -19   1  18   7\r\n\r\n   5   3  -4  -6 -12\r\n\r\n -15   6   2   2 -14\r\n\r\n  -9 -10  15  -5  -6\r\n\r\n -13 -15  -9   7   1";
            textBoxCndition_KMK.TextChanged += textBoxCndition_KMK_TextChanged;
            // 
            // buttonExecute_KMK
            // 
            buttonExecute_KMK.BackColor = Color.FromArgb(192, 0, 192);
            buttonExecute_KMK.Location = new Point(17, 245);
            buttonExecute_KMK.Name = "buttonExecute_KMK";
            buttonExecute_KMK.Size = new Size(122, 51);
            buttonExecute_KMK.TabIndex = 2;
            buttonExecute_KMK.Text = "Выполнить";
            buttonExecute_KMK.UseVisualStyleBackColor = false;
            buttonExecute_KMK.Click += buttonExecute_KMK_Click;
            // 
            // groupBoxOutputData_KMK
            // 
            groupBoxOutputData_KMK.Controls.Add(buttonHelp_KMK);
            groupBoxOutputData_KMK.Controls.Add(dataGridViewMatrixAnswer_KMK);
            groupBoxOutputData_KMK.Controls.Add(buttonExecute_KMK);
            groupBoxOutputData_KMK.Location = new Point(550, 23);
            groupBoxOutputData_KMK.Name = "groupBoxOutputData_KMK";
            groupBoxOutputData_KMK.Size = new Size(266, 302);
            groupBoxOutputData_KMK.TabIndex = 3;
            groupBoxOutputData_KMK.TabStop = false;
            groupBoxOutputData_KMK.Text = "Вывод данных";
            // 
            // buttonHelp_KMK
            // 
            buttonHelp_KMK.BackColor = Color.FromArgb(0, 192, 192);
            buttonHelp_KMK.Location = new Point(145, 245);
            buttonHelp_KMK.Name = "buttonHelp_KMK";
            buttonHelp_KMK.Size = new Size(51, 51);
            buttonHelp_KMK.TabIndex = 3;
            buttonHelp_KMK.Text = "?";
            buttonHelp_KMK.UseVisualStyleBackColor = false;
            buttonHelp_KMK.Click += buttonHelp_KMK_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(828, 342);
            Controls.Add(groupBoxCondition_KMK);
            Controls.Add(groupBoxOutputData_KMK);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 3 | Вариант 18 | Коровин М.К.";
            Load += FormMain_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrixAnswer_KMK).EndInit();
            groupBoxCondition_KMK.ResumeLayout(false);
            groupBoxCondition_KMK.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrix_KMK).EndInit();
            groupBoxOutputData_KMK.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewMatrixAnswer_KMK;
        private GroupBox groupBoxCondition_KMK;
        private TextBox textBoxCndition_KMK;
        private Button buttonExecute_KMK;
        private GroupBox groupBoxOutputData_KMK;
        private Button buttonHelp_KMK;
        private DataGridView dataGridViewMatrix_KMK;
    }
}
