using OneUserControl.Views.Ucs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace OneUserControl.Business
{
    public class MainWindowBusiness :DependencyObject
    {
        //public Visibility  StackVisibility   { get; set; }



        public Visibility StackVisibility
        {
            get { return (Visibility)GetValue(StackVisibilityProperty); }
            set { SetValue(StackVisibilityProperty, value); }
        }

        // Using a DependencyProperty as the backing store for StackVisibility.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty StackVisibilityProperty =
            DependencyProperty.Register("StackVisibility", typeof(Visibility), typeof(MainWindowBusiness), new PropertyMetadata(Visibility.Hidden));

        public DelegateCommand ShowStudentCommand { get; set; }
        public DelegateCommand ShowProfCommand { get; set; }
        public DelegateCommand LogoutCommand { get; set; }
        public MainWindowBusiness()
        {
            ShowStudentCommand = new DelegateCommand(ShowStudent);
            ShowProfCommand = new DelegateCommand(ShowProf);
            LogoutCommand = new DelegateCommand(Logout);
        }

        private void Logout()
        {
           MainWindow mainWindow = Application.Current.MainWindow as MainWindow;
            mainWindow.GrContent.Children.Clear();
            UcLogin ucLogin = new UcLogin();
            ucLogin.DataContext = new LoginBusiness();
            mainWindow.GrContent.Children.Add(ucLogin);
            StackVisibility = Visibility.Hidden;
        }

        private void ShowProf()
        {
            MainWindow mainWindow = Application.Current.MainWindow as MainWindow;
            mainWindow.GrContent.Children.Clear();

            UcGestion uc = new UcGestion();
            uc.DataContext = new ProfBusiness();
            mainWindow.GrContent.Children.Add(uc);

            StackVisibility = Visibility.Visible;
        }

        private void ShowStudent()
        {
            MainWindow mainWindow = Application.Current.MainWindow as MainWindow;
            mainWindow.GrContent.Children.Clear();

            UcGestion uc = new UcGestion();
            uc.DataContext = new StudentBusiness();
            mainWindow.GrContent.Children.Add(uc);

            StackVisibility = Visibility.Visible;
        }
    }
}
