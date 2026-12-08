using Tyuiu.KorovinMK.Sprint6.Task2.V6.Lib;
namespace Tyuiu.KorovinMK.Sprint6.Task2.V6
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();
        private void buttonDone_KMK_Click(object sender, EventArgs e)
        {
            dataGridViewFunction_KMK.Rows.Clear();
            chartFunction_KMK.Series[0].Points.Clear();
            this.chartFunction_KMK.Titles.Clear();
            try
            {
                int startStep = Convert.ToInt32(textBoxStartStep_KMK.Text);
                int stopStep = Convert.ToInt32(textBoxStopStep_KMK.Text);

                int len = ds.GetMassFunction(startStep, stopStep).Length;

                double[] valueArray;

                valueArray = new double[len];

                valueArray = ds.GetMassFunction(startStep, stopStep);

                this.chartFunction_KMK.Titles.Add("График функции f(x)");

                this.chartFunction_KMK.ChartAreas[0].AxisX.Title = "Ось X";
                this.chartFunction_KMK.ChartAreas[0].AxisY.Title = "Ось Y";

                for (int i = 0; i < len; i++)
                {
                    this.dataGridViewFunction_KMK.Rows.Add(Convert.ToString(startStep), Convert.ToString(valueArray[i]));
                    this.chartFunction_KMK.Series[0].Points.AddXY(startStep, valueArray[i]);

                    startStep++;
                }
                
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_KMK_Click_1(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 1 выполнил студент группы ИСТНб-26-1 Коровин Матвей Константинович", "Сообщение", MessageBoxButtons.OK);
        }
        private void buttonDone_KMK_MouseEnter(object sender, EventArgs e)
        {
            buttonDone_KMK.BackColor = Color.Red;
        }
        private void buttonDone_KMK_MouseLeave(object sender, EventArgs e)
        {
            buttonDone_KMK.BackColor = Color.Lime;
        }
    }
}

