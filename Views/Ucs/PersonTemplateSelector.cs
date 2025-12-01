using OneUserControl.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace OneUserControl.Views.Ucs
{
     public class PersonTemplateSelector : DataTemplateSelector
    {
        public DataTemplate StudentTemplate { get; set; }
        public DataTemplate ProfTemplate { get; set; }

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            if (item is Student) return StudentTemplate;
            if (item is Professeur) return ProfTemplate;
            return base.SelectTemplate(item, container);
        }
    }
}
