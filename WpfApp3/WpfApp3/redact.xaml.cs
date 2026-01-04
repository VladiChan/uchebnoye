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
using WpfApp3.model;

namespace WpfApp3
{
    /// <summary>
    /// Логика взаимодействия для redact.xaml
    /// </summary>
    public partial class redact : Window
    {
        public redact(Phone phone)
        {
            InitializeComponent();
            DataContext = phone;    
        }
        
        
        // вот тут,к примеру, еще должен быть обработчик кнопки редактирования,
        // где я из датаконтекста обновляю запись,  и сохраняю
        // (использовал AddOrUpdate(); для обновления)
        
    }
}
