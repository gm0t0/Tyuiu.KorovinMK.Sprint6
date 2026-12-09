using System.Diagnostics;
using Tyuiu.KorovinMK.Sprint6.Task4.V26.Lib;
namespace Tyuiu.KorovinMK.Sprint6.Task4.V26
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
            try
            {
                int startStep = Convert.ToInt32(textBoxStartStep_KMK.Text);
                int stopStep = Convert.ToInt32(textBoxStopStep_KMK.Text);

                double[] valueArray = ds.GetMassFunction(startStep, stopStep);
                int len = valueArray.Length;

                chartFunction_KMK.ChartAreas[0].AxisX.Title = "Ось X";
                chartFunction_KMK.ChartAreas[0].AxisY.Title = "Ось Y";
                textBoxResult_KMK.Text = "";
                chartFunction_KMK.Series[0].Points.Clear();

                for (int i = 0; i < len; i++)
                {
                    chartFunction_KMK.Series[0].Points.AddXY(startStep, valueArray[i]);
                    textBoxResult_KMK.AppendText(valueArray[i] + Environment.NewLine);
                    startStep++;
                }
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void textBoxStartStep_KMK_TextChanged(object sender, EventArgs e)
        {

        }

        private void chartFunction_KMK_Click(object sender, EventArgs e)
        {

        }

        private void buttonHelp_KMK_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 1 выполнил студент группы ИСТНб-26-1 Коровин Матвей Константинович", "Сообщение", MessageBoxButtons.OK);
        }

        private void buttonSaveFile_KMK_Click(object sender, EventArgs e)
        {
            try
            {
                string path = $@"{Directory.GetCurrentDirectory()}\OutPutFileTask4.txt";
                File.WriteAllText(path, textBoxResult_KMK.Text);

                DialogResult dialogResult = MessageBox.Show(
                    "Файл " + path + " сохранён успешно!\nОткрыть файл?",
                    "Сообщение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dialogResult == DialogResult.Yes)
                {
                    Process txt = new Process();
                    txt.StartInfo.FileName = "notepad.exe";
                    txt.StartInfo.Arguments = path;
                    txt.Start();
                }
            }
            catch
            {
                MessageBox.Show("Сбой при сохранении файла", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void groupBoxInputData_KMK_Enter(object sender, EventArgs e)
        {

        }

        private void FormMain_Load(object sender, EventArgs e)
        {

        }

        private void groupBoxOutputData_KMK_Enter(object sender, EventArgs e)
        {

        }
    }
}
