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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WPFInteractiveGUI
{
    public partial class MainWindow : Window
    {
        private Controller controller;
        public MainWindow()
        {
            InitializeComponent();
            controller = new Controller();            
            update();  // opdaterer GUI ved start
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            controller.DeletePerson();
            update(); 
        }


        void update() // min update metode til at opdatere GUI'en
        {
            person_cout_label.Content = "Person count: " + controller.PersonCount; // opdaterer person count label
            index_label.Content = "Current index: " + controller.PersonIndex; // opdaterer index label  

            // rydder felterne
            firstname_textbox.Clear(); 
            lastname_textbox.Clear();   
            age_textbox.Clear();    
            telephonenr_textbox.Clear(); 
            //

            delete_person_button.IsEnabled = controller.CurrentPerson != null;  // sletter knappen er enabled hvis der er en currentperson

            up_button.IsEnabled = controller.PersonIndex < controller.PersonCount - 1;  //up knappen er enabled hvis der er flere personer fremad i listen
            down_button.IsEnabled = controller.PersonIndex > 0;  // down knappen er enabled hvis der er flere personer bagud i listen   



        }
        private void newperson_button_Click(object sender, RoutedEventArgs e) // checker om felterne er enabled eller ej hvis de ikke er det enablede dem og opretter en ny person
        {

            controller.AddPerson();
            if (firstname_textbox.IsEnabled == false)
                (firstname_textbox.IsEnabled, lastname_textbox.IsEnabled, age_textbox.IsEnabled, telephonenr_textbox.IsEnabled) = (true, true, true, true);
            else 
                update();
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e) // navn
        {
           if(firstname_textbox.IsEnabled && firstname_textbox.Text != string.Empty)
            {
                controller.CurrentPerson.FirstName = firstname_textbox.Text ?? "";
            }   
        }

        private void TextBox_TextChanged_1(object sender, TextChangedEventArgs e) //age med check om det er et tal  
        {
            if(age_textbox.IsEnabled == true && controller.CurrentPerson != null)
            {
                bool check = int.TryParse(age_textbox.Text, out int age);
                if (check == false)
                {
                    age_textbox.Clear();
                    return;
                }
                else
                    controller.CurrentPerson.Age = age; 

            }
        }

        private void up_button_Click(object sender, RoutedEventArgs e)
        {

            controller.NextPerson();
            update();
            firstname_textbox.Text = controller.CurrentPerson?.FirstName ?? "";
            lastname_textbox.Text = controller.CurrentPerson?.LastName ?? "";
            age_textbox.Text = controller.CurrentPerson?.Age.ToString() ?? "";
            telephonenr_textbox.Text = controller.CurrentPerson?.TelephoneNo ?? "";
         
        }

        private void down_button_Click(object sender, RoutedEventArgs e)
        {
            controller.PrevPerson();
            update();
            firstname_textbox.Text = controller.CurrentPerson?.FirstName ?? ""; 
            lastname_textbox.Text = controller.CurrentPerson?.LastName ?? "";   
            age_textbox.Text = controller.CurrentPerson?.Age.ToString() ?? "";  
            telephonenr_textbox.Text = controller.CurrentPerson?.TelephoneNo ?? "";     
        }

        private void lastname_textbox_TextChanged(object sender, TextChangedEventArgs e) // lastname
        {
            if(lastname_textbox.IsEnabled && lastname_textbox.Text != string.Empty)
            {
                controller.CurrentPerson.LastName = lastname_textbox.Text;
            }
        }

        private void telephonenr_textbox_TextChanged(object sender, TextChangedEventArgs e) // phonenumber
        {
            if(telephonenr_textbox.IsEnabled && telephonenr_textbox.Text != string .Empty)
            {
                controller.CurrentPerson.TelephoneNo = telephonenr_textbox.Text;    
            }
        }
    }
}
