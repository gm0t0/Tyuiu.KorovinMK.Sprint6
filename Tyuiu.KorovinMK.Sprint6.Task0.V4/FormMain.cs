using Tyuiu.KorovinMK.Sprint6.Task0.V4.Lib;
namespace Tyuiu.KorovinMK.Sprint6.Task0.V4
{
    public partial class FormMain_KMK : Form
    {
        public FormMain_KMK()
        {
            InitializeComponent();
        }

        private void btnCalculate_KMK_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();
            try
            {
                textBoxResult_KMK.Text = Convert.ToString(ds.Calculate(Convert.ToInt32(textBoxVarX_KMK.Text)));
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void textBoxVarX_KMK_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar <= 47 || e.KeyChar >= 58) && (e.KeyChar != '.') && (e.KeyChar != 8))
            {
                e.Handled = true;
            }
        }

        private void textBoxTask_KMK_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
