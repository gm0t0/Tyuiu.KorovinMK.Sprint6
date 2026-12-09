namespace Tyuiu.KorovinMK.Sprint6.Task5.V5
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            groupBoxCondition_KMK = new GroupBox();
            textBox2 = new TextBox();
            buttonDone_KMK = new Button();
            buttonOpenFile_KMK = new Button();
            buttonHelp_KMK = new Button();
            groupBoxOutputData_KMK = new GroupBox();
            chartDiagramm_KMK = new System.Windows.Forms.DataVisualization.Charting.Chart();
            dataGridViewNums_KMK = new DataGridView();
            ColumnList = new DataGridViewTextBoxColumn();
            ColumnNumbers = new DataGridViewTextBoxColumn();
            groupBoxCondition_KMK.SuspendLayout();
            groupBoxOutputData_KMK.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartDiagramm_KMK).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewNums_KMK).BeginInit();
            SuspendLayout();
            // 
            // groupBoxCondition_KMK
            // 
            groupBoxCondition_KMK.Controls.Add(textBox2);
            groupBoxCondition_KMK.Location = new Point(12, 12);
            groupBoxCondition_KMK.Name = "groupBoxCondition_KMK";
            groupBoxCondition_KMK.Size = new Size(414, 100);
            groupBoxCondition_KMK.TabIndex = 0;
            groupBoxCondition_KMK.TabStop = false;
            groupBoxCondition_KMK.Text = "Условие";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(6, 22);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(402, 72);
            textBox2.TabIndex = 0;
            textBox2.Text = resources.GetString("textBox2.Text");
            // 
            // buttonDone_KMK
            // 
            buttonDone_KMK.Location = new Point(449, 35);
            buttonDone_KMK.Name = "buttonDone_KMK";
            buttonDone_KMK.Size = new Size(93, 58);
            buttonDone_KMK.TabIndex = 1;
            buttonDone_KMK.Text = "Выполнить";
            buttonDone_KMK.UseVisualStyleBackColor = true;
            buttonDone_KMK.Click += buttonDone_KMK_Click;
            // 
            // buttonOpenFile_KMK
            // 
            buttonOpenFile_KMK.Location = new Point(548, 35);
            buttonOpenFile_KMK.Name = "buttonOpenFile_KMK";
            buttonOpenFile_KMK.Size = new Size(93, 58);
            buttonOpenFile_KMK.TabIndex = 2;
            buttonOpenFile_KMK.Text = "Открыть файл";
            buttonOpenFile_KMK.UseVisualStyleBackColor = true;
            buttonOpenFile_KMK.Click += buttonOpenFile_KMK_Click;
            // 
            // buttonHelp_KMK
            // 
            buttonHelp_KMK.Location = new Point(647, 35);
            buttonHelp_KMK.Name = "buttonHelp_KMK";
            buttonHelp_KMK.Size = new Size(93, 58);
            buttonHelp_KMK.TabIndex = 3;
            buttonHelp_KMK.Text = "Справка";
            buttonHelp_KMK.UseVisualStyleBackColor = true;
            buttonHelp_KMK.Click += buttonHelp_KMK_Click;
            // 
            // groupBoxOutputData_KMK
            // 
            groupBoxOutputData_KMK.Controls.Add(chartDiagramm_KMK);
            groupBoxOutputData_KMK.Controls.Add(dataGridViewNums_KMK);
            groupBoxOutputData_KMK.Location = new Point(12, 131);
            groupBoxOutputData_KMK.Name = "groupBoxOutputData_KMK";
            groupBoxOutputData_KMK.Size = new Size(728, 465);
            groupBoxOutputData_KMK.TabIndex = 4;
            groupBoxOutputData_KMK.TabStop = false;
            groupBoxOutputData_KMK.Text = "Вывод данных";
            // 
            // chartDiagramm_KMK
            // 
            chartArea2.Name = "ChartArea1";
            chartDiagramm_KMK.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            chartDiagramm_KMK.Legends.Add(legend2);
            chartDiagramm_KMK.Location = new Point(239, 22);
            chartDiagramm_KMK.Name = "chartDiagramm_KMK";
            series2.ChartArea = "ChartArea1";
            series2.IsVisibleInLegend = false;
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            chartDiagramm_KMK.Series.Add(series2);
            chartDiagramm_KMK.Size = new Size(483, 428);
            chartDiagramm_KMK.TabIndex = 3;
            chartDiagramm_KMK.Text = "chart1";
            // 
            // dataGridViewNums_KMK
            // 
            dataGridViewNums_KMK.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewNums_KMK.Columns.AddRange(new DataGridViewColumn[] { ColumnList, ColumnNumbers });
            dataGridViewNums_KMK.Location = new Point(6, 22);
            dataGridViewNums_KMK.Name = "dataGridViewNums_KMK";
            dataGridViewNums_KMK.ReadOnly = true;
            dataGridViewNums_KMK.RowHeadersVisible = false;
            dataGridViewNums_KMK.RowHeadersWidth = 25;
            dataGridViewNums_KMK.ScrollBars = ScrollBars.Horizontal;
            dataGridViewNums_KMK.Size = new Size(132, 428);
            dataGridViewNums_KMK.TabIndex = 2;
            dataGridViewNums_KMK.CellContentClick += dataGridViewNums_KMK_CellContentClick;
            // 
            // ColumnList
            // 
            ColumnList.HeaderText = "";
            ColumnList.Name = "ColumnList";
            ColumnList.ReadOnly = true;
            ColumnList.Width = 50;
            // 
            // ColumnNumbers
            // 
            ColumnNumbers.HeaderText = "";
            ColumnNumbers.Name = "ColumnNumbers";
            ColumnNumbers.ReadOnly = true;
            ColumnNumbers.Width = 50;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(751, 609);
            Controls.Add(groupBoxOutputData_KMK);
            Controls.Add(buttonHelp_KMK);
            Controls.Add(buttonOpenFile_KMK);
            Controls.Add(buttonDone_KMK);
            Controls.Add(groupBoxCondition_KMK);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 5 | Вариант 5 | Коровин М.К.";
            groupBoxCondition_KMK.ResumeLayout(false);
            groupBoxCondition_KMK.PerformLayout();
            groupBoxOutputData_KMK.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartDiagramm_KMK).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewNums_KMK).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxCondition_KMK;
        private Button buttonDone_KMK;
        private Button buttonOpenFile_KMK;
        private Button buttonHelp_KMK;
        private GroupBox groupBoxOutputData_KMK;
        private TextBox textBox2;
        private TextBox textBox1;
        private DataGridView dataGridViewNums_KMK;
        private DataGridViewTextBoxColumn ColumnList;
        private DataGridViewTextBoxColumn ColumnNumbers;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDiagramm_KMK;
    }
}
