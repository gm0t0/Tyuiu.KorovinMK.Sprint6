using Tyuiu.KorovinMK.Sprint6.Task5.V5.Lib;
namespace Tyuiu.KorovinMK.Sprint6.Task5.V5
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();

        string path = @"C:\DataSprint6\InPutDataFileTask5V5.txt";

        private void buttonDone_KMK_Click(object sender, EventArgs e)
        {
            dataGridViewNums_KMK.ColumnCount = 2;
            dataGridViewNums_KMK.Columns[0].Width = 20;
            dataGridViewNums_KMK.Columns[1].Width = 50;

            this.chartDiagramm_KMK.ChartAreas[0].AxisX.Title = "Ось X";
            this.chartDiagramm_KMK.ChartAreas[0].AxisY.Title = "Ось Y";

            chartDiagramm_KMK.Series[0].Points.Clear();

            double[] numsMass = new double[ds.len];

            numsMass = ds.LoadFromDataFile(path);

            for (int i = 0; i < numsMass.Length; i++)
            {
                dataGridViewNums_KMK.Rows.Add(Convert.ToString(i), Convert.ToString(numsMass[i]));
                chartDiagramm_KMK.Series[0].Points.AddXY(i, numsMass[i]);
            }

        }

        private void dataGridViewNums_KMK_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void buttonOpenFile_KMK_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process txt = new System.Diagnostics.Process();
            txt.StartInfo.FileName = "notepad.exe";
            txt.StartInfo.Arguments = path;
            txt.Start();
        }

        private void buttonHelp_KMK_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 1 выполнил студент группы ИСТНб-26-1 Коровин Матвей Константинович", "Сообщение", MessageBoxButtons.OK);
        }
    }
}
