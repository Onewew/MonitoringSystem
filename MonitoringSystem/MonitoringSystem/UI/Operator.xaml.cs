using MonitoringSystem.Classes;
using MonitoringSystem.Pages;
using MySqlX.XDevAPI;
using PdfSharp.Pdf.Content.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading;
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

namespace MonitoringSystem.UI
{
    /// <summary>
    /// Логика взаимодействия для Operator.xaml
    /// </summary>
    public partial class Operator : UserControl
    {
        MainWindow mainWindow;
        Users users;
        public int count = 1;
        public Operator(MainWindow mainWindow, Users users)
        {
            InitializeComponent();
            this.mainWindow = mainWindow;
            this.users = users;
            count = 1;
            LoadItemsRequest();
            if(users.Role == "admin") EditB.Visibility = Visibility.Collapsed;
        }

        public void LoadItemsRequest()
        {
            OpID.Content = "Оператор №" + users.Id;
            OpFIO.Content = "ФИО: " + users.FIO;
            OpRole.Content = "Роль: " + users.Role;
            OpLogin.Content = "Логин: " + users.Login;
            OpPassword.Content = "Пароль: " + users.Password;
            count += Convert.ToInt32(users.Manufactory1);
            OPManufactory1.Content = "Цех №" + count;
            if (users.Manufactory2 != null && users.Manufactory2 != "" && users.Manufactory2 != "-1") { OpManufactory2.Content = "Цех №" + users.Manufactory2; }
            else OpManufactory2.Content = "Цех не указан";
        }

        private void Edit(object sender, RoutedEventArgs e)
        {
            mainWindow.frame.Navigate(new AdminPage(mainWindow, users));
        }
    }
}
