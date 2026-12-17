namespace Tyuiu.KorovinMK.Sprint6.Rewiew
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
            buttonDivision = new Button();
            textBoxX = new TextBox();
            textBoxY = new TextBox();
            textBoxAnswer = new TextBox();
            buttonPlus = new Button();
            groupBoxX = new GroupBox();
            groupBoxAnswer = new GroupBox();
            groupBoxY = new GroupBox();
            textBoxSign = new TextBox();
            buttonDone = new Button();
            buttonMinus = new Button();
            buttonMultiply = new Button();
            buttonClear = new Button();
            groupBoxX.SuspendLayout();
            groupBoxAnswer.SuspendLayout();
            groupBoxY.SuspendLayout();
            SuspendLayout();
            // 
            // buttonDivision
            // 
            buttonDivision.Location = new Point(424, 209);
            buttonDivision.Name = "buttonDivision";
            buttonDivision.Size = new Size(122, 52);
            buttonDivision.TabIndex = 3;
            buttonDivision.Text = "Разделить X на Y";
            buttonDivision.UseVisualStyleBackColor = true;
            buttonDivision.Click += buttonDivision_Click;
            // 
            // textBoxX
            // 
            textBoxX.Location = new Point(6, 47);
            textBoxX.Name = "textBoxX";
            textBoxX.Size = new Size(100, 23);
            textBoxX.TabIndex = 4;
            // 
            // textBoxY
            // 
            textBoxY.Location = new Point(6, 47);
            textBoxY.Name = "textBoxY";
            textBoxY.Size = new Size(100, 23);
            textBoxY.TabIndex = 5;
            textBoxY.TextChanged += textBoxY_TextChanged;
            // 
            // textBoxAnswer
            // 
            textBoxAnswer.Location = new Point(3, 45);
            textBoxAnswer.Name = "textBoxAnswer";
            textBoxAnswer.ReadOnly = true;
            textBoxAnswer.Size = new Size(100, 23);
            textBoxAnswer.TabIndex = 6;
            textBoxAnswer.TextChanged += textBoxAnswer_TextChanged;
            // 
            // buttonPlus
            // 
            buttonPlus.Location = new Point(43, 209);
            buttonPlus.Name = "buttonPlus";
            buttonPlus.Size = new Size(100, 52);
            buttonPlus.TabIndex = 7;
            buttonPlus.Text = "Сложить";
            buttonPlus.UseVisualStyleBackColor = true;
            buttonPlus.Click += buttonPlus_Click;
            // 
            // groupBoxX
            // 
            groupBoxX.Controls.Add(textBoxX);
            groupBoxX.Location = new Point(107, 95);
            groupBoxX.Name = "groupBoxX";
            groupBoxX.Size = new Size(112, 75);
            groupBoxX.TabIndex = 9;
            groupBoxX.TabStop = false;
            groupBoxX.Text = "Введите значение X";
            // 
            // groupBoxAnswer
            // 
            groupBoxAnswer.Controls.Add(textBoxAnswer);
            groupBoxAnswer.Location = new Point(488, 95);
            groupBoxAnswer.Name = "groupBoxAnswer";
            groupBoxAnswer.Size = new Size(109, 75);
            groupBoxAnswer.TabIndex = 10;
            groupBoxAnswer.TabStop = false;
            groupBoxAnswer.Text = "Ответ";
            // 
            // groupBoxY
            // 
            groupBoxY.Controls.Add(textBoxY);
            groupBoxY.Location = new Point(356, 95);
            groupBoxY.Name = "groupBoxY";
            groupBoxY.Size = new Size(113, 75);
            groupBoxY.TabIndex = 11;
            groupBoxY.TabStop = false;
            groupBoxY.Text = "Введите значение Y";
            // 
            // textBoxSign
            // 
            textBoxSign.Location = new Point(237, 142);
            textBoxSign.Name = "textBoxSign";
            textBoxSign.ReadOnly = true;
            textBoxSign.Size = new Size(100, 23);
            textBoxSign.TabIndex = 12;
            // 
            // buttonDone
            // 
            buttonDone.Location = new Point(566, 209);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(85, 52);
            buttonDone.TabIndex = 13;
            buttonDone.Text = "Решить ";
            buttonDone.UseVisualStyleBackColor = true;
            buttonDone.Click += buttonDone_Click;
            // 
            // buttonMinus
            // 
            buttonMinus.Location = new Point(177, 209);
            buttonMinus.Name = "buttonMinus";
            buttonMinus.Size = new Size(103, 52);
            buttonMinus.TabIndex = 14;
            buttonMinus.Text = "Вычесть Y из X ";
            buttonMinus.UseVisualStyleBackColor = true;
            buttonMinus.Click += buttonMinus_Click;
            // 
            // buttonMultiply
            // 
            buttonMultiply.Location = new Point(302, 209);
            buttonMultiply.Name = "buttonMultiply";
            buttonMultiply.Size = new Size(93, 52);
            buttonMultiply.TabIndex = 15;
            buttonMultiply.Text = "Умножить";
            buttonMultiply.UseVisualStyleBackColor = true;
            buttonMultiply.Click += buttonMultiply_Click;
            // 
            // buttonClear
            // 
            buttonClear.Location = new Point(302, 267);
            buttonClear.Name = "buttonClear";
            buttonClear.Size = new Size(93, 43);
            buttonClear.TabIndex = 16;
            buttonClear.Text = "Очистить";
            buttonClear.UseVisualStyleBackColor = true;
            buttonClear.Click += buttonClear_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonClear);
            Controls.Add(buttonMultiply);
            Controls.Add(buttonMinus);
            Controls.Add(buttonDone);
            Controls.Add(textBoxSign);
            Controls.Add(buttonPlus);
            Controls.Add(buttonDivision);
            Controls.Add(groupBoxX);
            Controls.Add(groupBoxY);
            Controls.Add(groupBoxAnswer);
            Name = "FormMain";
            Text = "Form1";
            groupBoxX.ResumeLayout(false);
            groupBoxX.PerformLayout();
            groupBoxAnswer.ResumeLayout(false);
            groupBoxAnswer.PerformLayout();
            groupBoxY.ResumeLayout(false);
            groupBoxY.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        
        private Button buttonDivision;
        private TextBox textBoxX;
        private TextBox textBoxY;
        private TextBox textBoxAnswer;
        private Button buttonPlus;
        private GroupBox groupBoxX;
        private GroupBox groupBoxAnswer;
        private GroupBox groupBoxY;
        private TextBox textBoxSign;
        private Button buttonDone;
        private Button buttonMinus;
        private Button buttonMultiply;
        private Button buttonClear;
    }
}
