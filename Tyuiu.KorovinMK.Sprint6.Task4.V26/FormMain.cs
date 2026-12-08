namespace Tyuiu.KorovinMK.Sprint6.Task4.V26
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private GroupBox groupBoxCondition_KMK;
        private TextBox textBoxCondition_KMK;
        private Button buttonExecute_KMK;
        private Button buttonSaveFile_KMK;
        private Button buttonHelp_KMK;
        private GroupBox groupBoxInputData_KMK;
        private GroupBox groupBoxStartStep_KMK;
        private GroupBox groupBoxStopStep_KMK;
        private GroupBox groupBoxOutputData_KMK;
        private TextBox textBox2;
        private TextBox textBoxAnswer_KMK;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private TextBox textBox3;

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            groupBoxCondition_KMK = new GroupBox();
            buttonExecute_KMK = new Button();
            buttonSaveFile_KMK = new Button();
            buttonHelp_KMK = new Button();
            groupBoxInputData_KMK = new GroupBox();
            groupBoxStartStep_KMK = new GroupBox();
            groupBoxStopStep_KMK = new GroupBox();
            groupBoxOutputData_KMK = new GroupBox();
            textBoxCondition_KMK = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBoxAnswer_KMK = new TextBox();
            chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            groupBoxCondition_KMK.SuspendLayout();
            groupBoxInputData_KMK.SuspendLayout();
            groupBoxStartStep_KMK.SuspendLayout();
            groupBoxStopStep_KMK.SuspendLayout();
            groupBoxOutputData_KMK.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chart1).BeginInit();
            SuspendLayout();
            // 
            // groupBoxCondition_KMK
            // 
            groupBoxCondition_KMK.Controls.Add(textBoxCondition_KMK);
            groupBoxCondition_KMK.Location = new Point(12, 12);
            groupBoxCondition_KMK.Name = "groupBoxCondition_KMK";
            groupBoxCondition_KMK.Size = new Size(319, 142);
            groupBoxCondition_KMK.TabIndex = 0;
            groupBoxCondition_KMK.TabStop = false;
            groupBoxCondition_KMK.Text = "Условия:";
            // 
            // buttonExecute_KMK
            // 
            buttonExecute_KMK.Location = new Point(637, 24);
            buttonExecute_KMK.Name = "buttonExecute_KMK";
            buttonExecute_KMK.Size = new Size(104, 40);
            buttonExecute_KMK.TabIndex = 1;
            buttonExecute_KMK.Text = "Выполнить";
            buttonExecute_KMK.UseVisualStyleBackColor = true;
            buttonExecute_KMK.Click += buttonExecute_KMK_Click;
            // 
            // buttonSaveFile_KMK
            // 
            buttonSaveFile_KMK.Location = new Point(637, 70);
            buttonSaveFile_KMK.Name = "buttonSaveFile_KMK";
            buttonSaveFile_KMK.Size = new Size(104, 40);
            buttonSaveFile_KMK.TabIndex = 2;
            buttonSaveFile_KMK.Text = "Сохранить";
            buttonSaveFile_KMK.UseVisualStyleBackColor = true;
            // 
            // buttonHelp_KMK
            // 
            buttonHelp_KMK.Location = new Point(637, 114);
            buttonHelp_KMK.Name = "buttonHelp_KMK";
            buttonHelp_KMK.Size = new Size(104, 40);
            buttonHelp_KMK.TabIndex = 3;
            buttonHelp_KMK.Text = "Справка";
            buttonHelp_KMK.UseVisualStyleBackColor = true;
            // 
            // groupBoxInputData_KMK
            // 
            groupBoxInputData_KMK.Controls.Add(groupBoxStartStep_KMK);
            groupBoxInputData_KMK.Controls.Add(groupBoxStopStep_KMK);
            groupBoxInputData_KMK.Location = new Point(353, 12);
            groupBoxInputData_KMK.Name = "groupBoxInputData_KMK";
            groupBoxInputData_KMK.Size = new Size(258, 142);
            groupBoxInputData_KMK.TabIndex = 4;
            groupBoxInputData_KMK.TabStop = false;
            groupBoxInputData_KMK.Text = "Ввод данных:";
            // 
            // groupBoxStartStep_KMK
            // 
            groupBoxStartStep_KMK.Controls.Add(textBox3);
            groupBoxStartStep_KMK.Location = new Point(6, 58);
            groupBoxStartStep_KMK.Name = "groupBoxStartStep_KMK";
            groupBoxStartStep_KMK.Size = new Size(112, 78);
            groupBoxStartStep_KMK.TabIndex = 0;
            groupBoxStartStep_KMK.TabStop = false;
            groupBoxStartStep_KMK.Text = "Старт шага:";
            // 
            // groupBoxStopStep_KMK
            // 
            groupBoxStopStep_KMK.Controls.Add(textBox2);
            groupBoxStopStep_KMK.Location = new Point(140, 58);
            groupBoxStopStep_KMK.Name = "groupBoxStopStep_KMK";
            groupBoxStopStep_KMK.Size = new Size(112, 78);
            groupBoxStopStep_KMK.TabIndex = 5;
            groupBoxStopStep_KMK.TabStop = false;
            groupBoxStopStep_KMK.Text = "Конеч шага:";
            // 
            // groupBoxOutputData_KMK
            // 
            groupBoxOutputData_KMK.Controls.Add(chart1);
            groupBoxOutputData_KMK.Controls.Add(textBoxAnswer_KMK);
            groupBoxOutputData_KMK.Location = new Point(12, 160);
            groupBoxOutputData_KMK.Name = "groupBoxOutputData_KMK";
            groupBoxOutputData_KMK.Size = new Size(737, 351);
            groupBoxOutputData_KMK.TabIndex = 6;
            groupBoxOutputData_KMK.TabStop = false;
            groupBoxOutputData_KMK.Text = "Вывод данных:";
            // 
            // textBoxCondition_KMK
            // 
            textBoxCondition_KMK.Location = new Point(6, 43);
            textBoxCondition_KMK.Multiline = true;
            textBoxCondition_KMK.Name = "textBoxCondition_KMK";
            textBoxCondition_KMK.ReadOnly = true;
            textBoxCondition_KMK.Size = new Size(307, 87);
            textBoxCondition_KMK.TabIndex = 7;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(6, 49);
            textBox2.Name = "textBox2";
            textBox2.ReadOnly = true;
            textBox2.Size = new Size(100, 23);
            textBox2.TabIndex = 8;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(6, 49);
            textBox3.Name = "textBox3";
            textBox3.ReadOnly = true;
            textBox3.Size = new Size(100, 23);
            textBox3.TabIndex = 9;
            // 
            // textBoxAnswer_KMK
            // 
            textBoxAnswer_KMK.Location = new Point(9, 23);
            textBoxAnswer_KMK.Multiline = true;
            textBoxAnswer_KMK.Name = "textBoxAnswer_KMK";
            textBoxAnswer_KMK.Size = new Size(304, 322);
            textBoxAnswer_KMK.TabIndex = 0;
            // 
            // chart1
            // 
            chartArea2.Name = "ChartArea1";
            chart1.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            chart1.Legends.Add(legend2);
            chart1.Location = new Point(341, 22);
            chart1.Name = "chart1";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            chart1.Series.Add(series2);
            chart1.Size = new Size(388, 322);
            chart1.TabIndex = 1;
            chart1.Text = "chart1";
            // 
            // Form1
            // 
            ClientSize = new Size(754, 523);
            Controls.Add(groupBoxOutputData_KMK);
            Controls.Add(groupBoxInputData_KMK);
            Controls.Add(buttonHelp_KMK);
            Controls.Add(buttonSaveFile_KMK);
            Controls.Add(buttonExecute_KMK);
            Controls.Add(groupBoxCondition_KMK);
            Name = "Form1";
            groupBoxCondition_KMK.ResumeLayout(false);
            groupBoxCondition_KMK.PerformLayout();
            groupBoxInputData_KMK.ResumeLayout(false);
            groupBoxStartStep_KMK.ResumeLayout(false);
            groupBoxStartStep_KMK.PerformLayout();
            groupBoxStopStep_KMK.ResumeLayout(false);
            groupBoxStopStep_KMK.PerformLayout();
            groupBoxOutputData_KMK.ResumeLayout(false);
            groupBoxOutputData_KMK.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chart1).EndInit();
            ResumeLayout(false);

        }

        private void buttonExecute_KMK_Click(object sender, EventArgs e)
        {

        }
    }
}
