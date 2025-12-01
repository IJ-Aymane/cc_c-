using Microsoft.Xaml.Behaviors.Media;
using OneUserControl.Models;
using OneUserControl.Views.Ucs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace OneUserControl.Business
{
    public class LoginBusiness
    {
        public DelegateCommand LoginCommand { get; set; }

        public Student etudiant { get; set; } = new Student();

        public LoginBusiness()
        {
            LoginCommand = new DelegateCommand(LoginAction);
        }

        private void LoginAction()
        {
            if (string.IsNullOrEmpty(etudiant.Email) || string.IsNullOrEmpty(etudiant.Password))
            {
                MessageBox.Show("Veuillez remplir les champs");
                return;
            }

            if (etudiant.Email=="1" && etudiant.Password=="1")
            {
                MainWindow mainWindow = App.Current.MainWindow as MainWindow;
                mainWindow.GrContent.Children.Clear();
                UcGestion ucGestion = new UcGestion();
                ucGestion.DataContext = new Business.StudentBusiness();
                mainWindow.GrContent.Children.Add(ucGestion);
                (mainWindow.DataContext as MainWindowBusiness).StackVisibility = System.Windows.Visibility.Visible;
            }
            else
            {
                MessageBox.Show("Email ou mot de passe incorrect");
            }
        }
    }
}
