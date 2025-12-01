using OneUserControl.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace OneUserControl.Business
{
    public class StudentBusiness : DependencyObject
    {
        public ObservableCollection<Student> ListOfObjects { get; set; } = new ObservableCollection<Student>();

        public object SelectedObject { get; set; }
        public Student CurrentStudent
        {
            get { return (Student)GetValue(CurrentStudentProperty); }
            set { SetValue(CurrentStudentProperty, value); }
        }

        public static readonly DependencyProperty CurrentStudentProperty =
            DependencyProperty.Register("CurrentStudent", typeof(Student), typeof(StudentBusiness), new PropertyMetadata(null));


        public string AddStudentContent { get; set; }
        public string EditStudentContent { get; set; }
        public string DeleteStudentContent { get; set; }
        public string Title { get; set; }
        public DelegateCommand AddCommand { get; set; }
        public DelegateCommand EditCommand { get; set; }
        public DelegateCommand DeleteCommand { get; set; }


        public StudentBusiness()
        {
            AddStudentContent = "Ajouter un étudiant";
            EditStudentContent = "Modifier un étudiant";
            DeleteStudentContent = "Supprimer un étudiant";
            Title = "Gestion des étudiants";

            AddCommand = new DelegateCommand(AddAction);
            EditCommand = new DelegateCommand(EditAction);
            DeleteCommand = new DelegateCommand(DeleteAction);


            for (int i = 0; i < 5; i++)
            {
                Student student = new Student()
                {
                    Nom = "Nom" + i,
                    Prenom = "Prenom" + i,
                };

                ListOfObjects.Add(student);
            }
        }
        

        private void DeleteAction()
        {

            if (SelectedObject == null)
            {
                MessageBox.Show("Veuillez sélectionner un élément à supprimer.");
                return;
            }
            if (MessageBox.Show($"Supprimer {((Student)SelectedObject).Nom} ?", "Confirmer", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                ListOfObjects.Remove(SelectedObject as Student);
            }
        }

        private void EditAction()
        {
            if (SelectedObject == null)
            {
                MessageBox.Show("Veuillez sélectionner un élément à modifier.");
                return;
            }
            CurrentStudent = SelectedObject as Student;
            var entry = new Views.DataEntry.StudentEntry();
            entry.DataContext = this;
            entry.ShowDialog();
        }

        private void AddAction()
        {
            CurrentStudent = new Student();
            var entry = new Views.DataEntry.StudentEntry();
            entry.DataContext = this;

            if (entry.ShowDialog() == true)
            {
                ListOfObjects.Add(CurrentStudent);
            }
        }
    }
}
