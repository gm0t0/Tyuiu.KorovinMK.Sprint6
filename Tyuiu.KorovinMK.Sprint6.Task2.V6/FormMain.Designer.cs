namespace Tyuiu.KorovinMK.Sprint6.Task2.V6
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            groupBoxConditin_KMK = new GroupBox();
            pictureBox1 = new PictureBox();
            textBoxConditin_KMK = new TextBox();
            groupBoxOutputData_KMK = new GroupBox();
            dataGridViewFunction_KMK = new DataGridView();
            ColumnX = new DataGridViewTextBoxColumn();
            ColumnFX = new DataGridViewTextBoxColumn();
            chartFunction_KMK = new System.Windows.Forms.DataVisualization.Charting.Chart();
            groupBoxStartStep_KMK = new GroupBox();
            textBoxStartStep_KMK = new TextBox();
            groupBoxStopStep_KMK = new GroupBox();
            textBoxStopStep_KMK = new TextBox();
            groupBoxInputData_KMK = new GroupBox();
            buttonHelp_KMK = new Button();
            buttonDone_KMK = new Button();
            groupBoxConditin_KMK.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBoxOutputData_KMK.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunction_KMK).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartFunction_KMK).BeginInit();
            groupBoxStartStep_KMK.SuspendLayout();
            groupBoxStopStep_KMK.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxConditin_KMK
            // 
            groupBoxConditin_KMK.Controls.Add(pictureBox1);
            groupBoxConditin_KMK.Controls.Add(textBoxConditin_KMK);
            groupBoxConditin_KMK.Location = new Point(31, 27);
            groupBoxConditin_KMK.Name = "groupBoxConditin_KMK";
            groupBoxConditin_KMK.Size = new Size(567, 266);
            groupBoxConditin_KMK.TabIndex = 0;
            groupBoxConditin_KMK.TabStop = false;
            groupBoxConditin_KMK.Text = "Условие";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Снимок_экрана_2026_12_08_225639;
            pictureBox1.Location = new Point(11, 82);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(322, 47);
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            // 
            // textBoxConditin_KMK
            // 
            textBoxConditin_KMK.Location = new Point(11, 31);
            textBoxConditin_KMK.Multiline = true;
            textBoxConditin_KMK.Name = "textBoxConditin_KMK";
            textBoxConditin_KMK.ReadOnly = true;
            textBoxConditin_KMK.Size = new Size(538, 34);
            textBoxConditin_KMK.TabIndex = 0;
            textBoxConditin_KMK.Text = "Протабулировать функцию f(x), записать ответ в даблицу и вывести график.  ";
            // 
            // groupBoxOutputData_KMK
            // 
            groupBoxOutputData_KMK.Controls.Add(dataGridViewFunction_KMK);
            groupBoxOutputData_KMK.Controls.Add(chartFunction_KMK);
            groupBoxOutputData_KMK.Location = new Point(633, 27);
            groupBoxOutputData_KMK.Name = "groupBoxOutputData_KMK";
            groupBoxOutputData_KMK.Size = new Size(649, 414);
            groupBoxOutputData_KMK.TabIndex = 1;
            groupBoxOutputData_KMK.TabStop = false;
            groupBoxOutputData_KMK.Text = "Вывод данных";
            // 
            // dataGridViewFunction_KMK
            // 
            dataGridViewFunction_KMK.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewFunction_KMK.Columns.AddRange(new DataGridViewColumn[] { ColumnX, ColumnFX });
            dataGridViewFunction_KMK.Location = new Point(20, 31);
            dataGridViewFunction_KMK.Name = "dataGridViewFunction_KMK";
            dataGridViewFunction_KMK.ReadOnly = true;
            dataGridViewFunction_KMK.RowHeadersVisible = false;
            dataGridViewFunction_KMK.Size = new Size(153, 377);
            dataGridViewFunction_KMK.TabIndex = 1;
            // 
            // ColumnX
            // 
            ColumnX.HeaderText = "X";
            ColumnX.Name = "ColumnX";
            ColumnX.ReadOnly = true;
            ColumnX.Width = 75;
            // 
            // ColumnFX
            // 
            ColumnFX.HeaderText = "f(X)";
            ColumnFX.Name = "ColumnFX";
            ColumnFX.ReadOnly = true;
            ColumnFX.Width = 75;
            // 
            // chartFunction_KMK
            // 
            chartArea1.Name = "ChartArea1";
            chartFunction_KMK.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartFunction_KMK.Legends.Add(legend1);
            chartFunction_KMK.Location = new Point(201, 31);
            chartFunction_KMK.Name = "chartFunction_KMK";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series1.IsVisibleInLegend = false;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartFunction_KMK.Series.Add(series1);
            chartFunction_KMK.Size = new Size(442, 377);
            chartFunction_KMK.TabIndex = 0;
            chartFunction_KMK.Text = "chart1";
            // 
            // groupBoxStartStep_KMK
            // 
            groupBoxStartStep_KMK.Controls.Add(textBoxStartStep_KMK);
            groupBoxStartStep_KMK.Location = new Point(36, 331);
            groupBoxStartStep_KMK.Name = "groupBoxStartStep_KMK";
            groupBoxStartStep_KMK.Size = new Size(145, 85);
            groupBoxStartStep_KMK.TabIndex = 2;
            groupBoxStartStep_KMK.TabStop = false;
            groupBoxStartStep_KMK.Text = "Старт шага:";
            // 
            // textBoxStartStep_KMK
            // 
            textBoxStartStep_KMK.Location = new Point(6, 36);
            textBoxStartStep_KMK.Name = "textBoxStartStep_KMK";
            textBoxStartStep_KMK.Size = new Size(100, 23);
            textBoxStartStep_KMK.TabIndex = 0;
            // 
            // groupBoxStopStep_KMK
            // 
            groupBoxStopStep_KMK.Controls.Add(textBoxStopStep_KMK);
            groupBoxStopStep_KMK.Location = new Point(219, 331);
            groupBoxStopStep_KMK.Name = "groupBoxStopStep_KMK";
            groupBoxStopStep_KMK.Size = new Size(145, 85);
            groupBoxStopStep_KMK.TabIndex = 3;
            groupBoxStopStep_KMK.TabStop = false;
            groupBoxStopStep_KMK.Text = "Конец шага:";
            // 
            // textBoxStopStep_KMK
            // 
            textBoxStopStep_KMK.Location = new Point(15, 36);
            textBoxStopStep_KMK.Name = "textBoxStopStep_KMK";
            textBoxStopStep_KMK.Size = new Size(100, 23);
            textBoxStopStep_KMK.TabIndex = 1;
            // 
            // groupBoxInputData_KMK
            // 
            groupBoxInputData_KMK.Location = new Point(31, 299);
            groupBoxInputData_KMK.Name = "groupBoxInputData_KMK";
            groupBoxInputData_KMK.Size = new Size(340, 142);
            groupBoxInputData_KMK.TabIndex = 4;
            groupBoxInputData_KMK.TabStop = false;
            groupBoxInputData_KMK.Text = "Ввод данных";
            // 
            // buttonHelp_KMK
            // 
            buttonHelp_KMK.BackColor = Color.IndianRed;
            buttonHelp_KMK.Location = new Point(392, 351);
            buttonHelp_KMK.Name = "buttonHelp_KMK";
            buttonHelp_KMK.Size = new Size(100, 52);
            buttonHelp_KMK.TabIndex = 5;
            buttonHelp_KMK.Text = "Справка";
            buttonHelp_KMK.UseVisualStyleBackColor = false;
            buttonHelp_KMK.Click += buttonHelp_KMK_Click_1;
            // 
            // buttonDone_KMK
            // 
            buttonDone_KMK.BackColor = Color.Lime;
            buttonDone_KMK.ForeColor = SystemColors.ControlText;
            buttonDone_KMK.Location = new Point(498, 351);
            buttonDone_KMK.Name = "buttonDone_KMK";
            buttonDone_KMK.Size = new Size(100, 52);
            buttonDone_KMK.TabIndex = 6;
            buttonDone_KMK.Text = "Выполнить";
            buttonDone_KMK.UseVisualStyleBackColor = false;
            buttonDone_KMK.Click += buttonDone_KMK_Click;
            buttonDone_KMK.MouseEnter += buttonDone_KMK_MouseEnter;
            buttonDone_KMK.MouseLeave += buttonDone_KMK_MouseLeave;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1307, 450);
            Controls.Add(buttonDone_KMK);
            Controls.Add(buttonHelp_KMK);
            Controls.Add(groupBoxStopStep_KMK);
            Controls.Add(groupBoxStartStep_KMK);
            Controls.Add(groupBoxOutputData_KMK);
            Controls.Add(groupBoxConditin_KMK);
            Controls.Add(groupBoxInputData_KMK);
            Name = "FormMain";
            Text = "Form1";
            groupBoxConditin_KMK.ResumeLayout(false);
            groupBoxConditin_KMK.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBoxOutputData_KMK.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunction_KMK).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartFunction_KMK).EndInit();
            groupBoxStartStep_KMK.ResumeLayout(false);
            groupBoxStartStep_KMK.PerformLayout();
            groupBoxStopStep_KMK.ResumeLayout(false);
            groupBoxStopStep_KMK.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxConditin_KMK;
        private GroupBox groupBoxOutputData_KMK;
        private GroupBox groupBoxStartStep_KMK;
        private GroupBox groupBoxStopStep_KMK;
        private TextBox textBoxStartStep_KMK;
        private TextBox textBoxStopStep_KMK;
        private GroupBox groupBoxInputData_KMK;
        private Button buttonHelp_KMK;
        private Button buttonDone_KMK;
        private PictureBox pictureBox1;
        private TextBox textBoxConditin_KMK;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFunction_KMK;
        private DataGridView dataGridViewFunction_KMK;
        private DataGridViewTextBoxColumn ColumnX;
        private DataGridViewTextBoxColumn ColumnFX;
    }
}
