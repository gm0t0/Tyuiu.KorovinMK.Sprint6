using System.IO;
using System.Text;
using Tyuiu.KorovinMK.Sprint6.Task7.V4.Lib;
namespace Tyuiu.KorovinMK.Sprint6.Task7.V4
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();

            openFileDialogTask_KMK.Filter = "Значение, разделенные запятыми(*.csv)|*.csv|Все файлы(*.*)|*.*";
            saveFileDialogMatrix_KMK.Filter = "Значение, разделенные запятыми(*.csv)|*.csv|Все файлы(*.*)|*.*";
        }

        static int rows;
        static int cols;
        static string openFilePath;
        DataService ds = new DataService();

        public static int[,] LoadFromFileData(string filePath);
        private void buttonOpenFile_KMK_Click(object sender, EventArgs e)
        {

        }

        private void buttonDone_KMK_Click(object sender, EventArgs e)
        {

        }

        private void buttonSaveFile_KMK_Click(object sender, EventArgs e)
        {

        }

        private void openFileDialogTask_KMK_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }
    }
}
