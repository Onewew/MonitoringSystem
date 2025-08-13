using MonitoringSystem.Classes;
using System.Data.SqlClient;
using System.Data;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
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

namespace MonitoringSystem.Pages
{
    /// <summary>
    /// Логика взаимодействия для Login.xaml
    /// </summary>
    public partial class Login : Page
    {
        MainWindow mainWindow;
        public Login(MainWindow mainWindow)
        {
            InitializeComponent();
            this.mainWindow = mainWindow;
        }

        private void authButton(object sender, RoutedEventArgs e)
        {
            if (loginTextBox.Text.Length != 0 && passwordBox.Password.Length != 0 && loginTextBox.Text != "Введите логин" && passwordBox.Password != "Введите пароль")
            {
                try
                {
                    DataTable result = Connection.Query($"SELECT * FROM [Users] WHERE Login='{loginTextBox.Text}' AND Password='{passwordBox.Password}'");
                    if (result.Rows.Count > 0)
                    {
                        if(result.Rows[0]["Role"].ToString() == "admin") mainWindow.frame.Navigate(new AdminPage(mainWindow));
                        else mainWindow.frame.Navigate(new test(mainWindow, result.Rows[0]["Manufactory1"].ToString(), result.Rows[0]["Manufactory2"].ToString()));
                    }
                    else MessageBox.Show("Неверное имя пользователя или пароль.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else MessageBox.Show("Заполните все поля");
        }

        private void showPasswordCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            string password = passwordBox.Password;

            passwordBox.Visibility = Visibility.Collapsed;
            pasVisible.Visibility = Visibility.Visible;
            pasVisible.Text = password;
        }

        private void showPasswordCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            passwordBox.Visibility = Visibility.Visible;
            pasVisible.Visibility = Visibility.Collapsed;
        }
    }
}
