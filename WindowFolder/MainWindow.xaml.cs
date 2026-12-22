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

namespace ConverterApp.WindowFolder
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private string Roles;
        private Dictionary<string, double> rates = new Dictionary<string, double>
        {
            { "RUB", 1.0 },
            { "USD", 92.5 },
            { "EUR", 100.2 }
        };

        public MainWindow(string role)
        {
            InitializeComponent();
            Roles = role;

            if (Roles == "admin")
                BtnUpdate.Visibility = Visibility.Visible;

            foreach (var key in rates.Keys)
            {
                CBFrom.Items.Add(key);
                CBTo.Items.Add(key);
            }
            CBFrom.SelectedIndex = 1; 
            CBTo.SelectedIndex = 0;
        }

        private void BtnConvert_Click(object sender, RoutedEventArgs e)
        {

        }

        private void BtnUpdate_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
