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

namespace P20260311_1
{
    /// <summary>
    /// Interaction logic for regisztracio.xaml
    /// </summary>
   
    public partial class regisztracio : Window
    {

        public regisztracio()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbNev.Text) ||
                dpSzul.SelectedDate == null)
            {
                MessageBox.Show("Minden mezőt ki kell tölteni!");
                return;
            }
            string agazat = (cbAgazat.SelectedItem as ComboBoxItem).Content.ToString();
            tanulo uj = new tanulo(
                tbNev.Text,
                agazat,
                dpSzul.SelectedDate.Value
            );

            Tarolo.Tanulok.Add(uj);
            Tarolo.AktualisFelhasznalo = uj;

            MessageBox.Show("Tanuló mentve!");

            // mezők törlése
            tbNev.Clear();
            dpSzul.SelectedDate = null;
        }
    }
 }
