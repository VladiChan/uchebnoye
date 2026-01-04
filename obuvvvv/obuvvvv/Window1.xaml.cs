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

using System.Data.Entity.Migrations;




namespace obuvvvv
{
    /// <summary>
    /// Логика взаимодействия для Window1.xaml
    /// </summary>
    public partial class Window1 : Window
    {
        ws45Entities conn = new ws45Entities();
        Tovar tov = new Tovar();
        bool dob_;


        public Window1(Tovar tovar, bool dob)
        {
            InitializeComponent();
            DataContext = tovar;
            tov = tovar;
            dob_ = dob;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if(dob_ == false)
            {
                conn.Tovar.AddOrUpdate(tov);
                conn.SaveChanges();
            }
            else if(dob_ == true)
            {
                conn.Tovar.Add(tov);
                conn.SaveChanges();
            }

        }
    }
}
