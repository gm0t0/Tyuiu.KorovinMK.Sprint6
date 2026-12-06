using Tyuiu.KorovinMK.Sprint6.Task1.V15.Lib;
namespace Tyuiu.KorovinMK.Sprint6.Task1.V15
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();
        

        private void pictureBoxFormula_KMK_Click(object sender, EventArgs e)
        {

        }

        private void groupBoxCondition_KMK_Enter(object sender, EventArgs e)
        {

        }
        private void textBoxStartValue_KMK_TextChanged(object sender, EventArgs e)
        {

        }
        private void textBoxStopValue_KMK_TextChanged(object sender, EventArgs e)
        {

        }


        private void textBoxCondition_KMK_TextChanged(object sender, EventArgs e)
        {

        }
        private void textBoxResult_KMK_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonExecute_KMK_Click(object sender, EventArgs e)
        {
            try
            {
                int startValue = Convert.ToInt32(textBoxStartValue_KMK.Text);
                int stopValue = Convert.ToInt32(textBoxStopValue_KMK.Text);

                string strLine;

                int len = ds.GetMassFunction(startValue, stopValue).Length;

                double[] valueArray;
                valueArray = new double[len];

                valueArray = ds.GetMassFunction(startValue, stopValue);

                textBoxResult_KMK.Text = "";
                textBoxResult_KMK.AppendText("+----------------------+" + Environment.NewLine);
                textBoxResult_KMK.AppendText("|     X    |     f(X)  |" + Environment.NewLine);
                textBoxResult_KMK.AppendText("+----------------------+" + Environment.NewLine);

                for(int i = 0; i < len; i++)
                {
                    strLine = String.Format("| {0,6}   |{1, 10:f2} |", startValue, valueArray[i]);
                    textBoxResult_KMK.AppendText(strLine + Environment.NewLine);
                    startValue++;
                }
                textBoxResult_KMK.AppendText("+----------------------+" + Environment.NewLine);
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void buttonHelp_KMK_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 1 выполнил студент группы ИСТНб-26-1 Коровин Матвей Константинович", "Сообщение", MessageBoxButtons.OK);
        }



    }
}
