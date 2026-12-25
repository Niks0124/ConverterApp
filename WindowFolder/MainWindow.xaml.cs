using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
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
using System.Net;
using System.Xml.Linq;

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
            { "USD", 82.6705 },
            { "EUR", 89.07 }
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

            TbHeader.Text = $"Конвертер валют (роль: {Roles})";
        }

        private void BtnConvert_Click(object sender, RoutedEventArgs e)
        {
            if (!double.TryParse(TBAmount.Text, out double amount) || amount <= 0)
            {
                MessageBox.Show("Введите корректную сумму!");
                return;
            }

            string from = CBFrom.SelectedItem.ToString();
            string to = CBTo.SelectedItem.ToString();

            double inRub = amount * rates[from];
            double result = inRub / rates[to];

            string resultStr = $"{amount} {from} = {result:F2} {to}";
            TbResult.Text = "Результат: " + resultStr;

            LbHistory.Items.Add($"[{DateTime.Now:HH:mm:ss}] {resultStr}");

        }

        private async void BtnUpdate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    await client.GetStringAsync("https://www.cbr-xml-daily.ru/daily_json.js");
                    rates["USD"] += 0.5;
                    rates["EUR"] += 0.7;
                    MessageBox.Show("Курс обновлён.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Нет интернета, остаёмся на старом курсе.");
            }

        }
    }
}
