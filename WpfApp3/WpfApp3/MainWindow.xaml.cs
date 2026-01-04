using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using WpfApp3.model;

namespace WpfApp3
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
  
    
    /// Проект не доделанный, просто вспоминал что и как к экзамену
    /// (формат демонстрационного - дана предметная область,
    /// разработать бд и приложение по работе с ней)
    /// Тут даже без бд,  просто работа с классом, заполненным мною же (просто я сейчас не городе,
    /// а этот проект не загружал на гит, что было на маке,  то и решил показать)
    /// 
    public partial class MainWindow : Window
    {
        public Collection<Phone> Phones {  get; set; }
        public MainWindow()
        {
            InitializeComponent();
            Phones = new ObservableCollection<Phone>
            {
                new Phone{id = 1, name = "qwerrtt", phoneNumber = 3434, status = 83 },
                new Phone{id = 2, name = "fdgdgdgdtt", phoneNumber = 2334, status = 45 },
                new Phone{id = 3, name = "sklfnsdlk", phoneNumber = 322, status = 34 },
                new Phone{id = 4, name = "jksjkdjdj", phoneNumber = 5544, status = 45 }


            };
            lisst.ItemsSource = Phones;

            
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Phone phone = (Phone)lisst.SelectedItem;
            if (phone!=null)
            {
                redact redact = new redact(phone);
                redact.ShowDialog();
            }
        }

        private void lisst_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (lisst.SelectedItem is Phone phone)
            {
                tb.Text = phone.id.ToString();
            }
            else { tb.Text = " "; }
        }
    }
}
