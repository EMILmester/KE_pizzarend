using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace KE_pizzarend
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        public class Pizza
        {
            public string Pizzaadat { get; set; }
            public Pizza(string pizzaadat)
            {
                Pizzaadat = pizzaadat;
            }


        }

        public List<Pizza> pizzak = new List<Pizza>();

        private void hozzaad(object sender, RoutedEventArgs e)
        {
            String tetel = "";
            if (m27.IsChecked == true)
                tetel += "27 cm-es pizza";
            else if (m32.IsChecked == true)
                tetel += "32 cm-es pizza";
            else if (m50.IsChecked == true)
                tetel += "50 cm-es pizza";
            else tetel += "Nincs méret kiválasztva";

            pizzak.Add(new Pizza (tetel));

            dataGrid.ItemsSource = pizzak;
            dataGrid.Items.Refresh();
        }
    }
}