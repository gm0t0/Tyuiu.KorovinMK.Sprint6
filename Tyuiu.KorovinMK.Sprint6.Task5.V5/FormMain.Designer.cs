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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            groupBoxCondition_KMK = new GroupBox();
            textBox2 = new TextBox();
            buttonDone_KMK = new Button();
            buttonOpenFile_KMK = new Button();
            buttonHelp_KMK = new Button();
            groupBoxOutputData_KMK = new GroupBox();
            textBox1 = new TextBox();
            chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            groupBoxCondition_KMK.SuspendLayout();
            groupBoxOutputData_KMK.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chart1).BeginInit();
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
            // 
            // buttonOpenFile_KMK
            // 
            buttonOpenFile_KMK.Location = new Point(548, 35);
            buttonOpenFile_KMK.Name = "buttonOpenFile_KMK";
            buttonOpenFile_KMK.Size = new Size(93, 58);
            buttonOpenFile_KMK.TabIndex = 2;
            buttonOpenFile_KMK.Text = "Открыть файл";
            buttonOpenFile_KMK.UseVisualStyleBackColor = true;
            // 
            // buttonHelp_KMK
            // 
            buttonHelp_KMK.Location = new Point(647, 35);
            buttonHelp_KMK.Name = "buttonHelp_KMK";
            buttonHelp_KMK.Size = new Size(93, 58);
            buttonHelp_KMK.TabIndex = 3;
            buttonHelp_KMK.Text = "Справка";
            buttonHelp_KMK.UseVisualStyleBackColor = true;
            // 
            // groupBoxOutputData_KMK
            // 
            groupBoxOutputData_KMK.Controls.Add(textBox1);
            groupBoxOutputData_KMK.Controls.Add(chart1);
            groupBoxOutputData_KMK.Location = new Point(12, 131);
            groupBoxOutputData_KMK.Name = "groupBoxOutputData_KMK";
            groupBoxOutputData_KMK.Size = new Size(728, 465);
            groupBoxOutputData_KMK.TabIndex = 4;
            groupBoxOutputData_KMK.TabStop = false;
            groupBoxOutputData_KMK.Text = "Вывод данных";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(6, 22);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(147, 428);
            textBox1.TabIndex = 1;
            // 
            // chart1
            // 
            chartArea1.Name = "ChartArea1";
            chart1.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chart1.Legends.Add(legend1);
            chart1.Location = new Point(174, 22);
            chart1.Name = "chart1";
            series1.ChartArea = "ChartArea1";
            series1.IsVisibleInLegend = false;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chart1.Series.Add(series1);
            chart1.Size = new Size(548, 428);
            chart1.TabIndex = 0;
            chart1.Text = "chart1";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(759, 609);
            Controls.Add(groupBoxOutputData_KMK);
            Controls.Add(buttonHelp_KMK);
            Controls.Add(buttonOpenFile_KMK);
            Controls.Add(buttonDone_KMK);
            Controls.Add(groupBoxCondition_KMK);
            Name = "FormMain";
            Text = "Form1";
            Load += this.FormMain_Load;
            groupBoxCondition_KMK.ResumeLayout(false);
            groupBoxCondition_KMK.PerformLayout();
            groupBoxOutputData_KMK.ResumeLayout(false);
            groupBoxOutputData_KMK.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chart1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxCondition_KMK;
        private Button buttonDone_KMK;
        private Button buttonOpenFile_KMK;
        private Button buttonHelp_KMK;
        private GroupBox groupBoxOutputData_KMK;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private TextBox textBox2;
        private TextBox textBox1;
    }
}
