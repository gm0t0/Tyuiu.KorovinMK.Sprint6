namespace Tyuiu.KorovinMK.Sprint6.Task7.V4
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
            groupBoxCondition_KMK = new GroupBox();
            textBox1 = new TextBox();
            groupBoxInput_KMK = new GroupBox();
            groupBoxOutput_KMK = new GroupBox();
            buttonOpenFile_KMK = new Button();
            buttonDone_KMK = new Button();
            buttonSaveFile_KMK = new Button();
            buttonHelp_KMK = new Button();
            panelTop_KMK = new Panel();
            panelTask_KMK = new Panel();
            panelOutput_KMK = new Panel();
            panelInput_KMK = new Panel();
            splitter1 = new Splitter();
            openFileDialogTask_KMK = new OpenFileDialog();
            saveFileDialogMatrix_KMK = new SaveFileDialog();
            groupBoxCondition_KMK.SuspendLayout();
            panelInput_KMK.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxCondition_KMK
            // 
            groupBoxCondition_KMK.Controls.Add(textBox1);
            groupBoxCondition_KMK.Location = new Point(16, 92);
            groupBoxCondition_KMK.Name = "groupBoxCondition_KMK";
            groupBoxCondition_KMK.Size = new Size(772, 100);
            groupBoxCondition_KMK.TabIndex = 0;
            groupBoxCondition_KMK.TabStop = false;
            groupBoxCondition_KMK.Text = "Условие";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(16, 20);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 23);
            textBox1.TabIndex = 0;
            // 
            // groupBoxInput_KMK
            // 
            groupBoxInput_KMK.Location = new Point(16, 198);
            groupBoxInput_KMK.Name = "groupBoxInput_KMK";
            groupBoxInput_KMK.Size = new Size(381, 240);
            groupBoxInput_KMK.TabIndex = 1;
            groupBoxInput_KMK.TabStop = false;
            groupBoxInput_KMK.Text = "Ввод";
            // 
            // groupBoxOutput_KMK
            // 
            groupBoxOutput_KMK.Location = new Point(395, 198);
            groupBoxOutput_KMK.Name = "groupBoxOutput_KMK";
            groupBoxOutput_KMK.Size = new Size(393, 240);
            groupBoxOutput_KMK.TabIndex = 2;
            groupBoxOutput_KMK.TabStop = false;
            groupBoxOutput_KMK.Text = "Вывод";
            // 
            // buttonOpenFile_KMK
            // 
            buttonOpenFile_KMK.Image = Properties.Resources.folder_64;
            buttonOpenFile_KMK.Location = new Point(16, 12);
            buttonOpenFile_KMK.Name = "buttonOpenFile_KMK";
            buttonOpenFile_KMK.Size = new Size(101, 74);
            buttonOpenFile_KMK.TabIndex = 3;
            buttonOpenFile_KMK.UseVisualStyleBackColor = true;
            buttonOpenFile_KMK.Click += buttonOpenFile_KMK_Click;
            // 
            // buttonDone_KMK
            // 
            buttonDone_KMK.Image = Properties.Resources.save_64;
            buttonDone_KMK.Location = new Point(142, 12);
            buttonDone_KMK.Name = "buttonDone_KMK";
            buttonDone_KMK.Size = new Size(75, 74);
            buttonDone_KMK.TabIndex = 4;
            buttonDone_KMK.UseVisualStyleBackColor = true;
            buttonDone_KMK.Click += buttonDone_KMK_Click;
            // 
            // buttonSaveFile_KMK
            // 
            buttonSaveFile_KMK.Location = new Point(232, 12);
            buttonSaveFile_KMK.Name = "buttonSaveFile_KMK";
            buttonSaveFile_KMK.Size = new Size(76, 74);
            buttonSaveFile_KMK.TabIndex = 5;
            buttonSaveFile_KMK.Text = "Сохранить файл";
            buttonSaveFile_KMK.UseVisualStyleBackColor = true;
            buttonSaveFile_KMK.Click += buttonSaveFile_KMK_Click;
            // 
            // buttonHelp_KMK
            // 
            buttonHelp_KMK.Location = new Point(680, 12);
            buttonHelp_KMK.Name = "buttonHelp_KMK";
            buttonHelp_KMK.Size = new Size(75, 74);
            buttonHelp_KMK.TabIndex = 6;
            buttonHelp_KMK.Text = "Справка";
            buttonHelp_KMK.UseVisualStyleBackColor = true;
            // 
            // panelTop_KMK
            // 
            panelTop_KMK.Dock = DockStyle.Top;
            panelTop_KMK.Location = new Point(0, 0);
            panelTop_KMK.Name = "panelTop_KMK";
            panelTop_KMK.Size = new Size(800, 86);
            panelTop_KMK.TabIndex = 7;
            // 
            // panelTask_KMK
            // 
            panelTask_KMK.Location = new Point(0, 89);
            panelTask_KMK.Name = "panelTask_KMK";
            panelTask_KMK.Size = new Size(788, 103);
            panelTask_KMK.TabIndex = 7;
            // 
            // panelOutput_KMK
            // 
            panelOutput_KMK.Location = new Point(397, 0);
            panelOutput_KMK.Name = "panelOutput_KMK";
            panelOutput_KMK.Size = new Size(419, 259);
            panelOutput_KMK.TabIndex = 7;
            // 
            // panelInput_KMK
            // 
            panelInput_KMK.Controls.Add(panelOutput_KMK);
            panelInput_KMK.Controls.Add(splitter1);
            panelInput_KMK.Location = new Point(0, 198);
            panelInput_KMK.Name = "panelInput_KMK";
            panelInput_KMK.Size = new Size(397, 259);
            panelInput_KMK.TabIndex = 7;
            // 
            // splitter1
            // 
            splitter1.Location = new Point(0, 0);
            splitter1.Name = "splitter1";
            splitter1.Size = new Size(3, 259);
            splitter1.TabIndex = 0;
            splitter1.TabStop = false;
            // 
            // openFileDialogTask_KMK
            // 
            openFileDialogTask_KMK.FileName = "openFileDialog1";
            openFileDialogTask_KMK.FileOk += openFileDialogTask_KMK_FileOk;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBoxCondition_KMK);
            Controls.Add(panelTask_KMK);
            Controls.Add(groupBoxInput_KMK);
            Controls.Add(panelInput_KMK);
            Controls.Add(groupBoxOutput_KMK);
            Controls.Add(buttonHelp_KMK);
            Controls.Add(buttonSaveFile_KMK);
            Controls.Add(buttonDone_KMK);
            Controls.Add(buttonOpenFile_KMK);
            Controls.Add(panelTop_KMK);
            Name = "FormMain";
            Text = "Спринт 6 Таск 7 Вариант 4 Коровин М.К.";
            groupBoxCondition_KMK.ResumeLayout(false);
            groupBoxCondition_KMK.PerformLayout();
            panelInput_KMK.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxCondition_KMK;
        private GroupBox groupBoxInput_KMK;
        private GroupBox groupBoxOutput_KMK;
        private Button buttonOpenFile_KMK;
        private Button buttonDone_KMK;
        private Button buttonSaveFile_KMK;
        private Button buttonHelp_KMK;
        private TextBox textBox1;
        private Panel panelTask_KMK;
        private Panel panelTop_KMK;
        private Panel panelOutput_KMK;
        private Panel panelInput_KMK;
        private Splitter splitter1;
        private OpenFileDialog openFileDialogTask_KMK;
        private SaveFileDialog saveFileDialogMatrix_KMK;
    }
}
