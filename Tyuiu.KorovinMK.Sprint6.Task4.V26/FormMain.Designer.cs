namespace Tyuiu.KorovinMK.Sprint6.Task4.V26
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
            groupBoxCondition_KMK = new GroupBox();
            pictureBoxFormula_KMK = new PictureBox();
            textBoxCondition_KMK = new TextBox();
            panelOutputData_KMK = new Panel();
            panelCondition_KMK = new Panel();
            buttonDone_KMK = new Button();
            buttonSaveFile_KMK = new Button();
            buttonHelp_KMK = new Button();
            groupBoxInputData_KMK = new GroupBox();
            panel1 = new Panel();
            textBoxResult_KMK = new TextBox();
            panelFunction_KMK = new Panel();
            chartFunction_KMK = new System.Windows.Forms.DataVisualization.Charting.Chart();
            groupBoxStartStep_KMK = new GroupBox();
            textBoxStartStep_KMK = new TextBox();
            groupBoxOutputData_KMK = new GroupBox();
            groupBoxStopStep_KMK = new GroupBox();
            textBoxStopStep_KMK = new TextBox();
            panelInputData_KMK = new Panel();
            panelOutput_KMK = new Panel();
            splitter1 = new Splitter();
            groupBoxCondition_KMK.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula_KMK).BeginInit();
            groupBoxInputData_KMK.SuspendLayout();
            panelFunction_KMK.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartFunction_KMK).BeginInit();
            groupBoxStartStep_KMK.SuspendLayout();
            groupBoxOutputData_KMK.SuspendLayout();
            groupBoxStopStep_KMK.SuspendLayout();
            panelInputData_KMK.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxCondition_KMK
            // 
            groupBoxCondition_KMK.Controls.Add(pictureBoxFormula_KMK);
            groupBoxCondition_KMK.Controls.Add(textBoxCondition_KMK);
            groupBoxCondition_KMK.Controls.Add(panelOutputData_KMK);
            groupBoxCondition_KMK.Controls.Add(panelCondition_KMK);
            groupBoxCondition_KMK.Location = new Point(12, 22);
            groupBoxCondition_KMK.Name = "groupBoxCondition_KMK";
            groupBoxCondition_KMK.Size = new Size(329, 126);
            groupBoxCondition_KMK.TabIndex = 0;
            groupBoxCondition_KMK.TabStop = false;
            groupBoxCondition_KMK.Text = "Условие";
            // 
            // pictureBoxFormula_KMK
            // 
            pictureBoxFormula_KMK.Image = Properties.Resources.Снимок_экрана_2026_12_09_192056;
            pictureBoxFormula_KMK.Location = new Point(6, 83);
            pictureBoxFormula_KMK.Name = "pictureBoxFormula_KMK";
            pictureBoxFormula_KMK.Size = new Size(242, 37);
            pictureBoxFormula_KMK.TabIndex = 1;
            pictureBoxFormula_KMK.TabStop = false;
            // 
            // textBoxCondition_KMK
            // 
            textBoxCondition_KMK.Location = new Point(6, 18);
            textBoxCondition_KMK.Multiline = true;
            textBoxCondition_KMK.Name = "textBoxCondition_KMK";
            textBoxCondition_KMK.Size = new Size(317, 62);
            textBoxCondition_KMK.TabIndex = 0;
            textBoxCondition_KMK.Text = "Написать программу, которая выводит таблицу значений функции f(X)";
            // 
            // panelOutputData_KMK
            // 
            panelOutputData_KMK.Location = new Point(346, 0);
            panelOutputData_KMK.Name = "panelOutputData_KMK";
            panelOutputData_KMK.Size = new Size(383, 126);
            panelOutputData_KMK.TabIndex = 2;
            panelOutputData_KMK.Paint += panel1_Paint;
            // 
            // panelCondition_KMK
            // 
            panelCondition_KMK.Dock = DockStyle.Top;
            panelCondition_KMK.Location = new Point(3, 19);
            panelCondition_KMK.Name = "panelCondition_KMK";
            panelCondition_KMK.Size = new Size(323, 107);
            panelCondition_KMK.TabIndex = 3;
            // 
            // buttonDone_KMK
            // 
            buttonDone_KMK.Location = new Point(282, 18);
            buttonDone_KMK.Name = "buttonDone_KMK";
            buttonDone_KMK.Size = new Size(95, 28);
            buttonDone_KMK.TabIndex = 1;
            buttonDone_KMK.Text = "Решить";
            buttonDone_KMK.UseVisualStyleBackColor = true;
            buttonDone_KMK.Click += buttonDone_KMK_Click;
            // 
            // buttonSaveFile_KMK
            // 
            buttonSaveFile_KMK.Location = new Point(282, 52);
            buttonSaveFile_KMK.Name = "buttonSaveFile_KMK";
            buttonSaveFile_KMK.Size = new Size(95, 28);
            buttonSaveFile_KMK.TabIndex = 2;
            buttonSaveFile_KMK.Text = "Сохранить";
            buttonSaveFile_KMK.UseVisualStyleBackColor = true;
            buttonSaveFile_KMK.Click += buttonSaveFile_KMK_Click;
            // 
            // buttonHelp_KMK
            // 
            buttonHelp_KMK.Location = new Point(282, 85);
            buttonHelp_KMK.Name = "buttonHelp_KMK";
            buttonHelp_KMK.Size = new Size(95, 28);
            buttonHelp_KMK.TabIndex = 3;
            buttonHelp_KMK.Text = "Справка";
            buttonHelp_KMK.UseVisualStyleBackColor = true;
            buttonHelp_KMK.Click += buttonHelp_KMK_Click;
            // 
            // groupBoxInputData_KMK
            // 
            groupBoxInputData_KMK.Controls.Add(panel1);
            groupBoxInputData_KMK.Controls.Add(textBoxResult_KMK);
            groupBoxInputData_KMK.Controls.Add(panelFunction_KMK);
            groupBoxInputData_KMK.Location = new Point(15, 157);
            groupBoxInputData_KMK.Name = "groupBoxInputData_KMK";
            groupBoxInputData_KMK.Size = new Size(746, 332);
            groupBoxInputData_KMK.TabIndex = 4;
            groupBoxInputData_KMK.TabStop = false;
            groupBoxInputData_KMK.Text = "Вывод данных";
            groupBoxInputData_KMK.Enter += groupBoxInputData_KMK_Enter;
            // 
            // panel1
            // 
            panel1.Location = new Point(0, -135);
            panel1.Name = "panel1";
            panel1.Size = new Size(340, 126);
            panel1.TabIndex = 2;
            panel1.Paint += panel1_Paint;
            // 
            // textBoxResult_KMK
            // 
            textBoxResult_KMK.Location = new Point(6, 23);
            textBoxResult_KMK.Multiline = true;
            textBoxResult_KMK.Name = "textBoxResult_KMK";
            textBoxResult_KMK.Size = new Size(180, 280);
            textBoxResult_KMK.TabIndex = 1;
            // 
            // panelFunction_KMK
            // 
            panelFunction_KMK.Controls.Add(splitter1);
            panelFunction_KMK.Controls.Add(chartFunction_KMK);
            panelFunction_KMK.Location = new Point(320, 0);
            panelFunction_KMK.Name = "panelFunction_KMK";
            panelFunction_KMK.Size = new Size(423, 329);
            panelFunction_KMK.TabIndex = 2;
            panelFunction_KMK.Paint += panel1_Paint;
            // 
            // chartFunction_KMK
            // 
            chartArea1.Name = "ChartArea1";
            chartFunction_KMK.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartFunction_KMK.Legends.Add(legend1);
            chartFunction_KMK.Location = new Point(13, 9);
            chartFunction_KMK.Name = "chartFunction_KMK";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series1.IsVisibleInLegend = false;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartFunction_KMK.Series.Add(series1);
            chartFunction_KMK.Size = new Size(384, 300);
            chartFunction_KMK.TabIndex = 0;
            chartFunction_KMK.Text = "chart1";
            chartFunction_KMK.Click += chartFunction_KMK_Click;
            // 
            // groupBoxStartStep_KMK
            // 
            groupBoxStartStep_KMK.Controls.Add(textBoxStartStep_KMK);
            groupBoxStartStep_KMK.Location = new Point(11, 33);
            groupBoxStartStep_KMK.Name = "groupBoxStartStep_KMK";
            groupBoxStartStep_KMK.Size = new Size(116, 69);
            groupBoxStartStep_KMK.TabIndex = 1;
            groupBoxStartStep_KMK.TabStop = false;
            groupBoxStartStep_KMK.Text = "Старт шага";
            // 
            // textBoxStartStep_KMK
            // 
            textBoxStartStep_KMK.Location = new Point(6, 35);
            textBoxStartStep_KMK.Name = "textBoxStartStep_KMK";
            textBoxStartStep_KMK.Size = new Size(100, 23);
            textBoxStartStep_KMK.TabIndex = 4;
            textBoxStartStep_KMK.TextChanged += textBoxStartStep_KMK_TextChanged;
            // 
            // groupBoxOutputData_KMK
            // 
            groupBoxOutputData_KMK.Controls.Add(buttonDone_KMK);
            groupBoxOutputData_KMK.Controls.Add(buttonHelp_KMK);
            groupBoxOutputData_KMK.Controls.Add(buttonSaveFile_KMK);
            groupBoxOutputData_KMK.Controls.Add(groupBoxStartStep_KMK);
            groupBoxOutputData_KMK.Controls.Add(groupBoxStopStep_KMK);
            groupBoxOutputData_KMK.Location = new Point(17, 10);
            groupBoxOutputData_KMK.Name = "groupBoxOutputData_KMK";
            groupBoxOutputData_KMK.Size = new Size(383, 126);
            groupBoxOutputData_KMK.TabIndex = 5;
            groupBoxOutputData_KMK.TabStop = false;
            groupBoxOutputData_KMK.Text = "Ввод данных";
            groupBoxOutputData_KMK.Enter += groupBoxOutputData_KMK_Enter;
            // 
            // groupBoxStopStep_KMK
            // 
            groupBoxStopStep_KMK.Controls.Add(textBoxStopStep_KMK);
            groupBoxStopStep_KMK.Location = new Point(142, 33);
            groupBoxStopStep_KMK.Name = "groupBoxStopStep_KMK";
            groupBoxStopStep_KMK.Size = new Size(116, 69);
            groupBoxStopStep_KMK.TabIndex = 6;
            groupBoxStopStep_KMK.TabStop = false;
            groupBoxStopStep_KMK.Text = "Конец шага";
            // 
            // textBoxStopStep_KMK
            // 
            textBoxStopStep_KMK.Location = new Point(10, 35);
            textBoxStopStep_KMK.Name = "textBoxStopStep_KMK";
            textBoxStopStep_KMK.Size = new Size(100, 23);
            textBoxStopStep_KMK.TabIndex = 5;
            // 
            // panelInputData_KMK
            // 
            panelInputData_KMK.Controls.Add(groupBoxOutputData_KMK);
            panelInputData_KMK.Location = new Point(356, 12);
            panelInputData_KMK.Name = "panelInputData_KMK";
            panelInputData_KMK.Size = new Size(405, 139);
            panelInputData_KMK.TabIndex = 2;
            panelInputData_KMK.Paint += panel1_Paint;
            // 
            // panelOutput_KMK
            // 
            panelOutput_KMK.Location = new Point(15, 157);
            panelOutput_KMK.Name = "panelOutput_KMK";
            panelOutput_KMK.Size = new Size(320, 332);
            panelOutput_KMK.TabIndex = 3;
            // 
            // splitter1
            // 
            splitter1.Location = new Point(0, 0);
            splitter1.Name = "splitter1";
            splitter1.Size = new Size(3, 329);
            splitter1.TabIndex = 1;
            splitter1.TabStop = false;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(773, 494);
            Controls.Add(groupBoxCondition_KMK);
            Controls.Add(panelInputData_KMK);
            Controls.Add(groupBoxInputData_KMK);
            Controls.Add(panelOutput_KMK);
            MaximumSize = new Size(2000, 2000);
            MinimumSize = new Size(789, 533);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 4 | Вариант 26 | Коровин М.К.";
            Load += FormMain_Load;
            groupBoxCondition_KMK.ResumeLayout(false);
            groupBoxCondition_KMK.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula_KMK).EndInit();
            groupBoxInputData_KMK.ResumeLayout(false);
            groupBoxInputData_KMK.PerformLayout();
            panelFunction_KMK.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartFunction_KMK).EndInit();
            groupBoxStartStep_KMK.ResumeLayout(false);
            groupBoxStartStep_KMK.PerformLayout();
            groupBoxOutputData_KMK.ResumeLayout(false);
            groupBoxStopStep_KMK.ResumeLayout(false);
            groupBoxStopStep_KMK.PerformLayout();
            panelInputData_KMK.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxCondition_KMK;
        private Button buttonDone_KMK;
        private Button buttonSaveFile_KMK;
        private Button buttonHelp_KMK;
        private GroupBox groupBoxInputData_KMK;
        private GroupBox groupBoxStartStep_KMK;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFunction_KMK;
        private GroupBox groupBoxOutputData_KMK;
        private TextBox textBoxCondition_KMK;
        private TextBox textBoxResult_KMK;
        private TextBox textBoxStartStep_KMK;
        private GroupBox groupBoxStopStep_KMK;
        private TextBox textBoxStopStep_KMK;
        private PictureBox pictureBoxFormula_KMK;
        private Panel panel1;
        private Panel panelOutputData_KMK;
        private Panel panelFunction_KMK;
        private Panel panelInputData_KMK;
        private Panel panelCondition_KMK;
        private Splitter splitter1;
        private Panel panelOutput_KMK;
    }
}
