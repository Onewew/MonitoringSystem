using MonitoringSystem.Classes;
using System;
using System.Collections.Generic;
using System.Data;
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
    /// Логика взаимодействия для AdminPage.xaml
    /// </summary>
    public partial class AdminPage : Page
    {
        MainWindow mainWindow;
        Users users;
        public int id;

        public AdminPage(MainWindow mainWindow)
        {
            InitializeComponent();
            this.mainWindow = mainWindow;
            LoadData();
        }

        public AdminPage(MainWindow mainWindow, Users users)
        {
            InitializeComponent();
            this.mainWindow = mainWindow;
            this.users = users;
            LoadData();

            try
            {
                id = users.Id;
                string[] split = users.FIO.Split(' ');
                Name.Text = split.Length > 0 ? split[0] : "";
                Surname.Text = split.Length > 1 ? split[1] : "";
                Patronymic.Text = split.Length > 2 ? split[2] : "";
                Login.Text = users.Login;
                Password.Text = users.Password;
                ManufactoryComboBox1.SelectedIndex = Convert.ToInt32(users.Manufactory1);

                if (!string.IsNullOrEmpty(users.Manufactory2))
                {
                    ManufactoryComboBox2.SelectedIndex = Convert.ToInt32(users.Manufactory2);
                    ManufactoryComboBox2.Visibility = Visibility.Visible;
                    ButtonAdd.Visibility = Visibility.Collapsed;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadData()
        {
            mainWindow.LoadUser();
            LoadUser();
            mainWindow.LoadLog1();
            LoadList1();
            mainWindow.LoadLog2();
            LoadList2();
            mainWindow.LoadLog3();
            LoadList3();
        }

        public List<Users> userRequest = new List<Users>();

        public void LoadUser()
        {
            parrentOper.Children.Clear();
            foreach (var request in mainWindow.userRequest.Where(r => r.Role != "admin"))
            {
                UI.Operator requestControl = new UI.Operator(mainWindow, request);
                requestControl.DataContext = request;
                parrentOper.Children.Add(requestControl);
            }
        }

        public void LoadList1()
        {
            LoadList(parrentWork1, mainWindow.logRequests1);
        }

        public void LoadList2()
        {
            LoadList(parrentWork2, mainWindow.logRequests2);
        }

        public void LoadList3()
        {
            LoadList(parrentWork3, mainWindow.logRequests3);
        }

        private void LoadList(StackPanel parentPanel, IEnumerable<MachineLog> logs)
        {
            parentPanel.Children.Clear();
            foreach (var request in logs)
            {
                UI.Machin requestControl = new UI.Machin(mainWindow, request);
                requestControl.DataContext = request;
                parentPanel.Children.Add(requestControl);
            }
        }

        private void DeleteAcc(object sender, RoutedEventArgs e)
        {
            DataTable result = Connection.Query($"DELETE FROM [Users] WHERE ID = '{id}'");
            mainWindow.LoadUser();
            LoadUser();
            OperatorManagement.Visibility = Visibility.Visible;
            CreateAccount.Visibility = Visibility.Collapsed;
            MessageBox.Show("Оператор успешно удалён");
        }

        private void CreateAcc(object sender, RoutedEventArgs e)
        {
            if (AddManufactoryButton.Content.ToString() == "Создать")
            {
                if (ValidateInput())
                {
                    DataTable result = Connection.Query($@"
                        INSERT INTO [Users] 
                        (Name,Surname,Patronymic,Login,Password,Role,Manufactory1,Manufactory2) 
                        VALUES 
                        ('{Name.Text}','{Surname.Text}','{Patronymic.Text}','{Login.Text}',
                        '{Password.Text}','user','{ManufactoryComboBox1.SelectedIndex}',
                        '{ManufactoryComboBox2.SelectedIndex}')");
                    mainWindow.LoadUser();
                    LoadUser();
                    OperatorManagement.Visibility = Visibility.Visible;
                    CreateAccount.Visibility = Visibility.Collapsed;
                    MessageBox.Show("Оператор успешно добавлен");
                }
            }
            else
            {
                if (ValidateInput())
                {
                    DataTable result = Connection.Query($@"
                        UPDATE [Users] SET 
                        Name = '{Name.Text}',
                        Surname = '{Surname.Text}',
                        Patronymic = '{Patronymic.Text}',
                        Login = '{Login.Text}',
                        Password = '{Password.Text}',
                        Manufactory1 = '{ManufactoryComboBox1.SelectedIndex}',
                        Manufactory2 = '{ManufactoryComboBox2.SelectedIndex}' 
                        WHERE ID = '{id}'");
                    mainWindow.LoadUser();
                    LoadUser();
                    OperatorManagement.Visibility = Visibility.Visible;
                    CreateAccount.Visibility = Visibility.Collapsed;
                    MessageBox.Show("Оператор успешно обновлен");
                }
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(Name.Text)) { MessageBox.Show("Введите имя"); return false; }
            if (string.IsNullOrWhiteSpace(Surname.Text)) { MessageBox.Show("Введите фамилию"); return false; }
            if (string.IsNullOrWhiteSpace(Patronymic.Text)) { MessageBox.Show("Введите отчество"); return false; }
            if (string.IsNullOrWhiteSpace(Login.Text)) { MessageBox.Show("Введите логин"); return false; }
            if (string.IsNullOrWhiteSpace(Password.Text)) { MessageBox.Show("Введите пароль"); return false; }
            if (ManufactoryComboBox1.SelectedIndex == -1) { MessageBox.Show("Выберете цех"); return false; }
            return true;
        }

        private void Exit(object sender, RoutedEventArgs e)
        {
            mainWindow.frame.Navigate(new Login(mainWindow));
        }

        private void Monitoring(object sender, RoutedEventArgs e)
        {
            mainWindow.frame.Navigate(new Monitoring(mainWindow));
        }

        private void BackOper(object sender, RoutedEventArgs e)
        {
            OperatorManagement.Visibility = Visibility.Visible;
            CreateAccount.Visibility = Visibility.Collapsed;
        }

        private void ChooseManu(object sender, RoutedEventArgs e)
        {
            ChooseWorkshops.Visibility = Visibility.Visible;
            OperatorManagement.Visibility = Visibility.Collapsed;
            CreateAccount.Visibility = Visibility.Collapsed;
        }

        private void OperatorMang(object sender, RoutedEventArgs e)
        {
            ChooseWorkshops.Visibility = Visibility.Collapsed;
            OperatorManagement.Visibility = Visibility.Visible;
            CreateAccount.Visibility = Visibility.Collapsed;
        }

        private void CreateRep(object sender, RoutedEventArgs e)
        {
            ChooseWorkshops.Visibility = Visibility.Collapsed;
            OperatorManagement.Visibility = Visibility.Collapsed;
            CreateAccount.Visibility = Visibility.Visible;
        }

        private void AddManufactory(object sender, RoutedEventArgs e)
        {
            AddManufactoryButton.Visibility = Visibility.Collapsed;
            ManufactoryComboBox2.Visibility = Visibility.Visible;
            ManufactoryLable.Visibility = Visibility.Visible;
        }

        private void Manuf1(object sender, RoutedEventArgs e)
        {
            ClearAllWorkPanels();
            Manufa1.Visibility = Visibility.Visible;
            LoadList1();
        }

        private void Manuf2(object sender, RoutedEventArgs e)
        {
            ClearAllWorkPanels();
            Manufa2.Visibility = Visibility.Visible;
            LoadList2();
        }

        private void Manuf3(object sender, RoutedEventArgs e)
        {
            ClearAllWorkPanels();
            Manufa3.Visibility = Visibility.Visible;
            LoadList3();
        }

        private void ClearAllWorkPanels()
        {
            parrentWork1.Children.Clear();
            parrentWork2.Children.Clear();
            parrentWork3.Children.Clear();
            Manufa1.Visibility = Visibility.Collapsed;
            Manufa2.Visibility = Visibility.Collapsed;
            Manufa3.Visibility = Visibility.Collapsed;
        }
    }
}