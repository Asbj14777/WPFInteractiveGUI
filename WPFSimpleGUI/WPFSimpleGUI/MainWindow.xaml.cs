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

namespace WPFSimpleGUI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e) // scroll down
        {
            string one = textbox1.Text; 
            string two = textbox2.Text; 
            string three = textbox3.Text;   
            string four = textbox4.Text;



            textbox1.Text = four; 
            textbox2.Text = one;
            textbox3.Text = two;    
            textbox4.Text = three;
        
            
        }

        private void Button_Click_1(object sender, RoutedEventArgs e) // scroll up
        {

            string one = textbox1.Text;
            string two = textbox2.Text;
            string three = textbox3.Text;
            string four = textbox4.Text;


            textbox1.Text = two; 
            textbox2.Text= three;   
            textbox3.Text = four;
            textbox4.Text = one;


        }

        private void Button_Click_2(object sender, RoutedEventArgs e) // clear
        {
            textbox1.Clear();
            textbox2.Clear(); 
            textbox3.Clear();   
            textbox4.Clear();   
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void TextBox_TextChanged_1(object sender, TextChangedEventArgs e)
        {

        }

        private void textbox1_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}