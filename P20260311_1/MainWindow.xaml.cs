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

namespace P20260311_1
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

        private void Belep_Click(object sender, RoutedEventArgs e)
        {
            jelentkezes j=new jelentkezes();
            j.Show();
        }

        private void Kilep_Click(object sender, RoutedEventArgs e)
        {

        }

        private void regisztracio_Click(object sender, RoutedEventArgs e)
        {
            regisztracio regisztracio = new regisztracio();
            regisztracio.Show();
        }
    }
}