using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WPFDialogGUI
{
    public partial class MainWindow : Window
    {

        public MainWindow()
        {
            InitializeComponent();

        }

        private void opret_sort_b_Click(object sender, RoutedEventArgs e)
        {
            dialog d = new dialog(this);    //this refererer til MainWindow 
            d.ShowDialog(); // viser dialog 
        }
    }
}