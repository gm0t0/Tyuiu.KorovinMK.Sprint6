using Tyuiu.KorovinMK.Sprint6.Task6.V12.Lib;
namespace Tyuiu.KorovinMK.Sprint6.Task6.V12
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();
        string openFilePath = "";
        private void buttonOpenFile_KMK_Click(object sender, EventArgs e)
        {
            openFileDialogTask_KMK.ShowDialog();
            openFilePath = openFileDialogTask_KMK.FileName;
            textBoxInput_KMK.Text = File.ReadAllText(openFilePath);
            groupBoxOutput_KMK.Text = groupBoxOutput_KMK.Text + " " + openFileDialogTask_KMK.FileName;
            buttonDone_KMK.Enabled = true;


        }

        private void buttonDone_KMK_Click(object sender, EventArgs e)
        {
            string str = "";
            textBoxResult_KMK.Text = ds.CollectTextFromFile(openFilePath);
        }

        private void textBoxResult_KMK_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonHelp_KMK_Click(object sender, EventArgs e)
        {
            FormAbout formAbout = new FormAbout();
            formAbout.ShowDialog();
        }

        private void toolTip1_Popup(object sender, PopupEventArgs e)
        {

        }
    }
}
