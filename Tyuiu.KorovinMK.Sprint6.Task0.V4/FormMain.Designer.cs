namespace Tyuiu.KorovinMK.Sprint6.Task0.V4
{
    partial class FormMain_KMK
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain_KMK));
            btnCalculate_KMK = new Button();
            textBoxResult_KMK = new TextBox();
            textBoxVarX_KMK = new TextBox();
            textBoxTask_KMK = new TextBox();
            textBoxCondition_KMK = new TextBox();
            groupBoxValueX_KMK = new GroupBox();
            groupBoxAnswer_KMK = new GroupBox();
            pictureBoxFormula_KMK = new PictureBox();
            groupBoxValueX_KMK.SuspendLayout();
            groupBoxAnswer_KMK.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula_KMK).BeginInit();
            SuspendLayout();
            // 
            // btnCalculate_KMK
            // 
            btnCalculate_KMK.Location = new Point(0, 58);
            btnCalculate_KMK.Name = "btnCalculate_KMK";
            btnCalculate_KMK.Size = new Size(153, 42);
            btnCalculate_KMK.TabIndex = 0;
            btnCalculate_KMK.Tag = "";
            btnCalculate_KMK.Text = "Решить";
            btnCalculate_KMK.UseVisualStyleBackColor = true;
            btnCalculate_KMK.Click += btnCalculate_KMK_Click;
            // 
            // textBoxResult_KMK
            // 
            textBoxResult_KMK.Location = new Point(6, 22);
            textBoxResult_KMK.Name = "textBoxResult_KMK";
            textBoxResult_KMK.ReadOnly = true;
            textBoxResult_KMK.Size = new Size(141, 23);
            textBoxResult_KMK.TabIndex = 3;
            // 
            // textBoxVarX_KMK
            // 
            textBoxVarX_KMK.Location = new Point(6, 21);
            textBoxVarX_KMK.Name = "textBoxVarX_KMK";
            textBoxVarX_KMK.Size = new Size(117, 23);
            textBoxVarX_KMK.TabIndex = 4;
            textBoxVarX_KMK.KeyPress += textBoxVarX_KMK_KeyPress;
            // 
            // textBoxTask_KMK
            // 
            textBoxTask_KMK.Location = new Point(26, 43);
            textBoxTask_KMK.Multiline = true;
            textBoxTask_KMK.Name = "textBoxTask_KMK";
            textBoxTask_KMK.ReadOnly = true;
            textBoxTask_KMK.Size = new Size(750, 240);
            textBoxTask_KMK.TabIndex = 5;
            textBoxTask_KMK.Text = "Вычислить выражение по формуле.";
            textBoxTask_KMK.TextChanged += textBoxTask_KMK_TextChanged;
            // 
            // textBoxCondition_KMK
            // 
            textBoxCondition_KMK.Location = new Point(12, 12);
            textBoxCondition_KMK.Multiline = true;
            textBoxCondition_KMK.Name = "textBoxCondition_KMK";
            textBoxCondition_KMK.ReadOnly = true;
            textBoxCondition_KMK.Size = new Size(776, 426);
            textBoxCondition_KMK.TabIndex = 7;
            textBoxCondition_KMK.Text = "Условие";
            // 
            // groupBoxValueX_KMK
            // 
            groupBoxValueX_KMK.Controls.Add(textBoxVarX_KMK);
            groupBoxValueX_KMK.Location = new Point(81, 303);
            groupBoxValueX_KMK.Name = "groupBoxValueX_KMK";
            groupBoxValueX_KMK.Size = new Size(132, 50);
            groupBoxValueX_KMK.TabIndex = 8;
            groupBoxValueX_KMK.TabStop = false;
            groupBoxValueX_KMK.Text = "Введите значение X";
            // 
            // groupBoxAnswer_KMK
            // 
            groupBoxAnswer_KMK.Controls.Add(textBoxResult_KMK);
            groupBoxAnswer_KMK.Controls.Add(btnCalculate_KMK);
            groupBoxAnswer_KMK.Location = new Point(612, 303);
            groupBoxAnswer_KMK.Name = "groupBoxAnswer_KMK";
            groupBoxAnswer_KMK.Size = new Size(153, 100);
            groupBoxAnswer_KMK.TabIndex = 9;
            groupBoxAnswer_KMK.TabStop = false;
            groupBoxAnswer_KMK.Text = "Ответ";
            // 
            // pictureBoxFormula_KMK
            // 
            pictureBoxFormula_KMK.Image = (Image)resources.GetObject("pictureBoxFormula_KMK.Image");
            pictureBoxFormula_KMK.Location = new Point(427, 67);
            pictureBoxFormula_KMK.Name = "pictureBoxFormula_KMK";
            pictureBoxFormula_KMK.Size = new Size(349, 50);
            pictureBoxFormula_KMK.TabIndex = 10;
            pictureBoxFormula_KMK.TabStop = false;
            // 
            // FormMain_KMK
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLightLight;
            ClientSize = new Size(800, 450);
            Controls.Add(pictureBoxFormula_KMK);
            Controls.Add(groupBoxValueX_KMK);
            Controls.Add(textBoxTask_KMK);
            Controls.Add(groupBoxAnswer_KMK);
            Controls.Add(textBoxCondition_KMK);
            Name = "FormMain_KMK";
            Text = "Спринт 6 | Таск 0 | Вариант 4 | Коровин М. К.";
            groupBoxValueX_KMK.ResumeLayout(false);
            groupBoxValueX_KMK.PerformLayout();
            groupBoxAnswer_KMK.ResumeLayout(false);
            groupBoxAnswer_KMK.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula_KMK).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCalculate_KMK;
        private TextBox textBoxResult_KMK;
        private TextBox textBoxVarX_KMK;
        private TextBox textBoxTask_KMK;
        private TextBox textBoxCondition_KMK;
        private GroupBox groupBoxValueX_KMK;
        private GroupBox groupBoxAnswer_KMK;
        private PictureBox pictureBoxFormula_KMK;
    }
}
