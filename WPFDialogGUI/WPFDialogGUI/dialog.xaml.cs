using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace WPFDialogGUI
{
    public partial class dialog : Window
    {
        private MainWindow _mainWindow;

        public dialog(MainWindow mainWindow)
        {
            InitializeComponent();
            _mainWindow = mainWindow;
        }
 
        private void ValidateInputs() // checker bare om der er noget i tekst boksene
        {
            ok_button.IsEnabled =
                !string.IsNullOrWhiteSpace(navn_textbox.Text) && //null or whitespace checker om der er noget i tekst boksene   
                !string.IsNullOrWhiteSpace(image_text.Text) &&
                !string.IsNullOrWhiteSpace(pro_tid_text.Text) &&
                !string.IsNullOrWhiteSpace(halvering_text.Text) &&
                !string.IsNullOrWhiteSpace(size_text.Text);
        }

        private void Button_Click(object sender, RoutedEventArgs e) // OK button    
        {
            try // prøver at lave en ny blomst sort og tilføje den til listen og skrive den i textboxen 
            {
                    FlowerSort sort = new FlowerSort(navn_textbox.Text, image_text.Text, int.Parse(pro_tid_text.Text), int.Parse(halvering_text.Text), int.Parse(size_text.Text));
                    _mainWindow.blomst_sort_textbox.AppendText(sort.ToString());
                    sort.AddSort(sort); 
                    
                }
                catch(Exception a) // hvis der er en fejl fanger den den her
            {
                    MessageBox.Show($"{a.Message}");  
                }
            finally // uanset hvad lukker den vinduet fordi det har jeg løst til 
            {
                    this.Close();   
                }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e) // fortyd button  
        {
            this.Close();    //lukker vinduet, var ikke helt sikker på om det skulle være noget andet som at .clear() alle tekst bokse men det giver mest mening at lukke vinduet   
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e) // navn tekst
        {
           ValidateInputs(); // kalder validate inputs for at sikre at ok button er disabled hvis der er noget galt, det sker hver eneste gang at der bliver ændret i teksten 

        }

        private void image_text_TextChanged(object sender, TextChangedEventArgs e) // image tekst   
        {
            ValidateInputs();  // kalder validate inputs for at sikre at ok button er disabled hvis der er noget galt, det sker hver eneste gang at der bliver ændret i teksten 
        }

        private void pro_tid_text_TextChanged(object sender, TextChangedEventArgs e) // produktion Tid
        {
            ValidateInputs();  // kalder validate inputs for at sikre at ok button er disabled hvis der er noget galt, det sker hver eneste gang at der bliver ændret i teksten 
        }

        private void halvering_text_TextChanged(object sender, TextChangedEventArgs e) //halv veringstid    teskst
        {
            ValidateInputs();  // kalder validate inputs for at sikre at ok button er disabled hvis der er noget galt, det sker hver eneste gang at der bliver ændret i teksten 
        }

        private void size_text_TextChanged(object sender, TextChangedEventArgs e) // size tekst 
        {
            ValidateInputs(); // kalder validate inputs for at sikre at ok button er disabled hvis der er noget galt, det sker hver eneste gang at der bliver ændret i teksten 
        }

        private void pro_tid_text_LostFocus(object sender, RoutedEventArgs e) // produktions tekst
        {
            ValidateInputs(); // kalder validate inputs for at sikre at ok button er disabled hvis der er noget galt, det sker hver eneste gang at der bliver ændret i teksten 
        }

        private void image_text_LostFocus(object sender, RoutedEventArgs e) // image tekst lost focus er at det først sker når
        {
            try
            {
                image1.Source = new BitmapImage(new Uri(image_text.Text, UriKind.RelativeOrAbsolute));
            }
            catch (Exception s)
            {
                MessageBox.Show($"{s.Message}");
            }
        }
    }
}
