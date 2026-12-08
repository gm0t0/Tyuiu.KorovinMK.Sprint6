using Tyuiu.KorovinMK.Sprint6.Task3.V18.Lib;
namespace Tyuiu.KorovinMK.Sprint6.Task3.V18
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();
        int[,] mtrx = new int[,] {   { -19, -19,   1,   18,   7  },
                                     {  5,    3,  -4,  -6,  -12  },
                                     { -15,   6,   2,   2,  -14  },
                                     { -9,  -10,  15,  -5,   -6  },
                                     { -13, -15,  -9,   7,    1  }};
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void buttonExecute_KMK_Click(object sender, EventArgs e)
        {
            int rows = mtrx.GetUpperBound(0) + 1;
            int cols = mtrx.Length / rows;

            dataGridViewMatrixAnswer_KMK.ColumnCount = cols;
            dataGridViewMatrixAnswer_KMK.RowCount = rows;

            for (int i = 0; i <= rows - 1; i++)
            {
                for (int j = 0; j <= cols - 1; j++)
                {
                    dataGridViewMatrixAnswer_KMK.Columns[j].Width = 25;
                }
            }

            for (int i = 0; i <= rows - 1; i++)
            {
                for (int j = 0; j <= cols - 1; j++)
                {
                    if (i == 3 && mtrx[i, j] % 2 == 0)
                    {
                        mtrx[i, j] = 0;
                    }
                    dataGridViewMatrixAnswer_KMK.Rows[i].Cells[j].Value = mtrx[i, j];
                }
            }

        }

        private void buttonHelp_KMK_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 3 выполнил студент группы ИСТНб-26-1 Коровин Матвей Константинович", "Сообщение", MessageBoxButtons.OK);
        }

        private void FormMain_Load(object sender, EventArgs e)
        {

            int rows = mtrx.GetUpperBound(0) + 1;
            int cols = mtrx.Length / rows;

            dataGridViewMatrix_KMK.ColumnCount = cols;
            dataGridViewMatrix_KMK.RowCount = rows;

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    dataGridViewMatrix_KMK.Columns[j].Width = 25;
                }
            }

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    dataGridViewMatrix_KMK.Rows[i].Cells[j].Value = Convert.ToString(mtrx[i, j]);
                }
            }
        }

        private void textBoxCndition_KMK_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridViewMatrix_KMK_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
