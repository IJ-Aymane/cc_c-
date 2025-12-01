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


    public class ProfBusiness : DependencyObject
    {
        public ObservableCollection<Professeur> ListOfObjects { get; set; } = new ObservableCollection<Professeur>();

        public object SelectedObject { get; set; }

        public Professeur CurrentProf
        {
            get { return (Professeur)GetValue(CurrentProfProperty); }
            set { SetValue(CurrentProfProperty, value); }
        }

        public static readonly DependencyProperty CurrentProfProperty =
            DependencyProperty.Register("CurrentProf", typeof(Professeur), typeof(ProfBusiness), new PropertyMetadata(null));

        public string AddStudentContent { get; set; }
        public string EditStudentContent { get; set; }
        public string DeleteStudentContent { get; set; }

        public string Title { get; set; }

        public DelegateCommand AddCommand { get; set; }
        public DelegateCommand EditCommand { get; set; }
        public DelegateCommand DeleteCommand { get; set; }

        public ProfBusiness()
        {
            AddStudentContent = "Ajouter un Prof";
            EditStudentContent = "Modifier un Prof";
            DeleteStudentContent = "Supprimer un Prof";
            Title = "Gestion des Professeurs";

            AddCommand = new DelegateCommand(AddAction);
            EditCommand = new DelegateCommand(EditAction);
            DeleteCommand = new DelegateCommand(DeleteAction);


            for (int i = 0; i < 5 ; i++)
            {
                Professeur prof = new Professeur()
                {
                    Nom = "Nomprof" + i,
                    Prenom = "Prenomprof" + i,
                };

                ListOfObjects.Add(prof);
            }

        }


        private void AddAction()
        {
            CurrentProf = new Professeur();
            var entry = new Views.DataEntry.ProfEntry();
            entry.DataContext = this;

            if (entry.ShowDialog() == true)
            {
                ListOfObjects.Add(CurrentProf);
            }
        }

        private void EditAction()
        {

            if (SelectedObject == null)
            {
                MessageBox.Show("Veuillez sélectionner un élément à modifier.");
                return;
            }
            CurrentProf = SelectedObject as Professeur;
            var entry = new Views.DataEntry.ProfEntry();
            entry.DataContext = this;
            entry.ShowDialog();
        }

        private void DeleteAction()
        {
            if (SelectedObject == null)
            {
                MessageBox.Show("Veuillez sélectionner un élément à supprimer.");
                return;
            }
            if (MessageBox.Show($"Supprimer {((Professeur)SelectedObject).Nom} ?", "Confirmer", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                ListOfObjects.Remove(SelectedObject as Professeur);
            }


        }
    }
}   
