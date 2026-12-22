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
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = TBLogin.Text.Trim();
            string pass = PBPassword.Password;

            if (login == "admin" && pass == "123")
            {
                OpenMain("admin");
            }
            else if (login == "user" && pass == "456")
            {
                OpenMain("user");
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль!");
            }
        }

        private void OpenMain(string role)
        {
            MainWindow main = new MainWindow(role);
            main.Show();
            this.Close();
        }
    }
}
