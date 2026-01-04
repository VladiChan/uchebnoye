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
using System.Data.Entity;



using obuvvvv.model;

namespace obuvvvv
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
   
    
    
    
    /// Проект так же использовался для подготовки, я думал, что задание будет сложнее
    /// Пытался работать с триггерами в ХАМЛ, чисто по метаниту учился это делать
    /// Возникнет вопрос - почему фреймворк, та потому что у меня в
    /// учебном заведении только на нем и пишут (большинство ребят вообще винформы используют )
    /// по этому мера вынужденная,  но в целом, суть понятна 
    /// скорее всего у меня множество ошибок,  не соблюдение архитектуры и т.д. - но это все самостоятельное изучение
    /// в написании этих проектов нейросеть ни разу не использовалась,  ни для чего



    public partial class MainWindow : Window
    {
        ws45Entities conn = new ws45Entities();
        ObservableCollection<TovarView> tovarView = new ObservableCollection<TovarView>();

        public MainWindow()
        {
            InitializeComponent();
            Update();
        }

        private void Update()
        {
            tovarView.Clear();
            List<Tovar> tov = conn.Tovar.ToList();
            foreach(var tovar in tov)
            {
                bool hasHighDiscount = tovar.Skidka > 15;
                tovarView.Add(new TovarView(tovar, hasHighDiscount));
                lisst.ItemsSource = tovarView;
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Tovar tovar = (Tovar)lisst.SelectedItem;
            if (tovar != null)
            {
                conn.Tovar.Remove(tovar);
                conn.SaveChanges();
                lisst.ItemsSource = conn.Tovar.ToList();
                MessageBox.Show("ddd");
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            Tovar tovar = (Tovar)lisst.SelectedItem;
            Window1 window1 = new Window1(tovar, false);
            window1.ShowDialog();
            lisst.ItemsSource = conn.Tovar.ToList();
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            Tovar tovar = new Tovar();
            Window1 window1 = new Window1(tovar,true);
            window1.ShowDialog();
            lisst.ItemsSource = conn.Tovar.ToList();
        }
    }
}
