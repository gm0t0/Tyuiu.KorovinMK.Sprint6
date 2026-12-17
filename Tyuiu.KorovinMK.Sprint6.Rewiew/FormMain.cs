using Tyuiu.KorovinMK.Sprint6.Rewiew.Lib;
namespace Tyuiu.KorovinMK.Sprint6.Rewiew
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();

        private void textBoxAnswer_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxY_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonPlus_Click(object sender, EventArgs e)
        {
            textBoxSign.Clear();
            textBoxSign.Text += "+";

        }

        private void buttonMinus_Click(object sender, EventArgs e)
        {
            textBoxSign.Clear();
            textBoxSign.Text += "-";


        }

        private void buttonMultiply_Click(object sender, EventArgs e)
        {
            textBoxSign.Clear();
            textBoxSign.Text += "*";
        }

        private void buttonDivision_Click(object sender, EventArgs e)
        {
            textBoxSign.Clear();
            textBoxSign.Text += "/";
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            int x = Convert.ToInt32(textBoxX.Text);
            int y = Convert.ToInt32(textBoxY.Text);

            double result = 0;

            switch (textBoxSign.Text)
            {
                case "+":
                    result = ds.CalculatePlus(x, y);
                    break;

                case "-":
                    result = ds.CalculateMinus(x, y);
                    break;

                case "*":
                    result = ds.CalculateMultiply(x, y);
                    break;

                case "/":
                    if (y == 0)
                    {
                        MessageBox.Show("На ноль делить нельзя!");
                        return;
                    }

                    result = ds.CalculateDivision(x, y);
                    break;

                default:
                    MessageBox.Show("Выберите операцию!");
                    return;
            }

            textBoxAnswer.Text = Convert.ToString(result);
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            textBoxX.Clear();
            textBoxY.Clear();
            textBoxSign.Clear();
            textBoxAnswer.Clear();
        }
    }
}
