namespace Tyuiu.KorovinMK.Sprint6.Task6.V12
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            groupBoxCondition_KMK = new GroupBox();
            textBox1 = new TextBox();
            buttonOpenFile_KMK = new Button();
            buttonDone_KMK = new Button();
            buttonHelp_KMK = new Button();
            groupBoxInput_KMK = new GroupBox();
            textBoxInput_KMK = new TextBox();
            groupBoxOutput_KMK = new GroupBox();
            textBoxResult_KMK = new TextBox();
            openFileDialogTask_KMK = new OpenFileDialog();
            toolTip1 = new ToolTip(components);
            groupBoxCondition_KMK.SuspendLayout();
            groupBoxInput_KMK.SuspendLayout();
            groupBoxOutput_KMK.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxCondition_KMK
            // 
            groupBoxCondition_KMK.Controls.Add(textBox1);
            groupBoxCondition_KMK.Location = new Point(12, 126);
            groupBoxCondition_KMK.Name = "groupBoxCondition_KMK";
            groupBoxCondition_KMK.Size = new Size(800, 74);
            groupBoxCondition_KMK.TabIndex = 0;
            groupBoxCondition_KMK.TabStop = false;
            groupBoxCondition_KMK.Text = "Условие";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(3, 19);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(791, 49);
            textBox1.TabIndex = 0;
            textBox1.Text = resources.GetString("textBox1.Text");
            // 
            // buttonOpenFile_KMK
            // 
            buttonOpenFile_KMK.Image = Properties.Resources.folder_64;
            buttonOpenFile_KMK.Location = new Point(12, 29);
            buttonOpenFile_KMK.Name = "buttonOpenFile_KMK";
            buttonOpenFile_KMK.Size = new Size(75, 81);
            buttonOpenFile_KMK.TabIndex = 1;
            toolTip1.SetToolTip(buttonOpenFile_KMK, "Открыть файл. \r\nВыберите нужный файл для обработки.");
            buttonOpenFile_KMK.UseVisualStyleBackColor = true;
            buttonOpenFile_KMK.Click += buttonOpenFile_KMK_Click;
            // 
            // buttonDone_KMK
            // 
            buttonDone_KMK.Enabled = false;
            buttonDone_KMK.Image = Properties.Resources.save_64;
            buttonDone_KMK.Location = new Point(120, 29);
            buttonDone_KMK.Name = "buttonDone_KMK";
            buttonDone_KMK.Size = new Size(75, 81);
            buttonDone_KMK.TabIndex = 2;
            buttonDone_KMK.UseVisualStyleBackColor = true;
            buttonDone_KMK.Click += buttonDone_KMK_Click;
            // 
            // buttonHelp_KMK
            // 
            buttonHelp_KMK.Location = new Point(737, 29);
            buttonHelp_KMK.Name = "buttonHelp_KMK";
            buttonHelp_KMK.Size = new Size(75, 81);
            buttonHelp_KMK.TabIndex = 3;
            buttonHelp_KMK.Text = "Справка";
            buttonHelp_KMK.UseVisualStyleBackColor = true;
            buttonHelp_KMK.Click += buttonHelp_KMK_Click;
            // 
            // groupBoxInput_KMK
            // 
            groupBoxInput_KMK.Controls.Add(textBoxInput_KMK);
            groupBoxInput_KMK.Location = new Point(12, 206);
            groupBoxInput_KMK.Name = "groupBoxInput_KMK";
            groupBoxInput_KMK.Size = new Size(400, 288);
            groupBoxInput_KMK.TabIndex = 4;
            groupBoxInput_KMK.TabStop = false;
            groupBoxInput_KMK.Text = "Ввод";
            // 
            // textBoxInput_KMK
            // 
            textBoxInput_KMK.Location = new Point(6, 22);
            textBoxInput_KMK.Multiline = true;
            textBoxInput_KMK.Name = "textBoxInput_KMK";
            textBoxInput_KMK.Size = new Size(379, 260);
            textBoxInput_KMK.TabIndex = 0;
            // 
            // groupBoxOutput_KMK
            // 
            groupBoxOutput_KMK.Controls.Add(textBoxResult_KMK);
            groupBoxOutput_KMK.Location = new Point(412, 206);
            groupBoxOutput_KMK.Name = "groupBoxOutput_KMK";
            groupBoxOutput_KMK.Size = new Size(400, 288);
            groupBoxOutput_KMK.TabIndex = 4;
            groupBoxOutput_KMK.TabStop = false;
            groupBoxOutput_KMK.Text = "Вывод";
            // 
            // textBoxResult_KMK
            // 
            textBoxResult_KMK.Location = new Point(18, 22);
            textBoxResult_KMK.Multiline = true;
            textBoxResult_KMK.Name = "textBoxResult_KMK";
            textBoxResult_KMK.Size = new Size(376, 260);
            textBoxResult_KMK.TabIndex = 0;
            textBoxResult_KMK.TextChanged += textBoxResult_KMK_TextChanged;
            // 
            // openFileDialogTask_KMK
            // 
            openFileDialogTask_KMK.FileName = "openFileDialog_KMK";
            // 
            // toolTip1
            // 
            toolTip1.ToolTipIcon = ToolTipIcon.Info;
            toolTip1.ToolTipTitle = "Подзаголовок";
            toolTip1.Popup += toolTip1_Popup;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(824, 506);
            Controls.Add(groupBoxOutput_KMK);
            Controls.Add(groupBoxInput_KMK);
            Controls.Add(buttonHelp_KMK);
            Controls.Add(buttonDone_KMK);
            Controls.Add(buttonOpenFile_KMK);
            Controls.Add(groupBoxCondition_KMK);
            Name = "FormMain";
            Text = "Form1";
            groupBoxCondition_KMK.ResumeLayout(false);
            groupBoxCondition_KMK.PerformLayout();
            groupBoxInput_KMK.ResumeLayout(false);
            groupBoxInput_KMK.PerformLayout();
            groupBoxOutput_KMK.ResumeLayout(false);
            groupBoxOutput_KMK.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxCondition_KMK;
        private Button buttonOpenFile_KMK;
        private Button buttonDone_KMK;
        private Button buttonHelp_KMK;
        private GroupBox groupBoxInput_KMK;
        private GroupBox groupBoxOutput_KMK;
        private OpenFileDialog openFileDialogTask_KMK;
        private ToolTip toolTip1;
        private TextBox textBoxInput_KMK;
        private TextBox textBoxResult_KMK;
        private TextBox textBox1;
    }
}
