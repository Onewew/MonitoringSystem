using MonitoringSystem.Classes;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MonitoringSystem.Pages
{
    /// <summary>
    /// Логика взаимодействия для test.xaml
    /// </summary>
    public partial class test : Page
    {
        MainWindow mainWindow;
        String manuf1;
        String manuf2;
        public test(MainWindow mainWindow, String manuf1, String manuf2)
        {
            InitializeComponent();
            this.mainWindow = mainWindow;
            this.manuf1 = manuf1;
            this.manuf2 = manuf2;
            mainWindow.LoadLog1();
            mainWindow.LoadLog2();
            mainWindow.LoadLog3();
            LoadList();
            if (manuf1 == "0") { manufact1.Visibility = Visibility.Visible; }
            else if (manuf1 == "1") { manufact2left.Visibility = Visibility.Visible; }
            else if (manuf1 == "2")  { manufact3left.Visibility = Visibility.Visible; }

            if (manuf2 == "0") { manufact1.Visibility = Visibility.Visible; }
            else if (manuf2 == "1") { manufact2right.Visibility = Visibility.Visible; }
            else if (manuf2 == "2") { manufact3right.Visibility = Visibility.Visible; }
        }

        private void Exit(object sender, RoutedEventArgs e)
        {
            mainWindow.frame.Navigate(new Login(mainWindow));
        }

        public void LoadList()
        {
            parrent1.Children.Clear();
            parrent2.Children.Clear();
            parrent3.Children.Clear();
            int count = 0;
            int count1 = 0;
            int count2 = 0;
            int count3 = 0;
            int count4 = 0;
            int count5 = 0;
            int count6 = 0;
            int count7 = 0;
            int count8 = 0;
            if (manuf1 == "0")
            {
                foreach (var request in mainWindow.logRequests1)
                {
                    count++;
                    if (request.WorkMode == 1) count1++;
                    else if (request.WorkMode == 2) count2++;
                    else if (request.WorkMode == 3) count3++;
                    else if (request.WorkMode == 4) count4++;
                    else if (request.WorkMode == 5) count5++;
                    else if (request.WorkMode == 6) count6++;
                    else if (request.WorkMode == 7) count7++;
                    else if (request.WorkMode == 8) count8++;
                    UI.Machin requestControl = new UI.Machin(mainWindow, request);
                    requestControl.DataContext = request;
                    parrent1.Children.Add(requestControl);
                    Field1.Visibility = Visibility.Visible;
                    Field11.Visibility = Visibility.Collapsed;
                    Field12.Visibility = Visibility.Collapsed;
                }
            }
            else if (manuf1 == "1")
            {
                foreach (var request in mainWindow.logRequests2)
                {
                    count++;
                    if (request.WorkMode == 1) count1++;
                    else if (request.WorkMode == 2) count2++;
                    else if (request.WorkMode == 3) count3++;
                    else if (request.WorkMode == 4) count4++;
                    else if (request.WorkMode == 5) count5++;
                    else if (request.WorkMode == 6) count6++;
                    else if (request.WorkMode == 7) count7++;
                    else if (request.WorkMode == 8) count8++;
                    UI.Machin requestControl = new UI.Machin(mainWindow, request);
                    requestControl.DataContext = request;
                    parrent2.Children.Add(requestControl);
                    Field1.Visibility = Visibility.Collapsed;
                    Field11.Visibility = Visibility.Visible;
                    Field12.Visibility = Visibility.Collapsed;
                }
            }
            else if (manuf1 == "2")
            {
                foreach (var request in mainWindow.logRequests3)
                {
                    count++;
                    if (request.WorkMode == 1) count1++;
                    else if (request.WorkMode == 2) count2++;
                    else if (request.WorkMode == 3) count3++;
                    else if (request.WorkMode == 4) count4++;
                    else if (request.WorkMode == 5) count5++;
                    else if (request.WorkMode == 6) count6++;
                    else if (request.WorkMode == 7) count7++;
                    else if (request.WorkMode == 8) count8++;
                    UI.Machin requestControl = new UI.Machin(mainWindow, request);
                    requestControl.DataContext = request;
                    parrent3.Children.Add(requestControl);
                    Field1.Visibility = Visibility.Collapsed;
                    Field11.Visibility = Visibility.Collapsed;
                    Field12.Visibility = Visibility.Visible;
                }
            }

            if (manuf2 == "0")
            {
                foreach (var request in mainWindow.logRequests1)
                {
                    count++;
                    if (request.WorkMode == 1) count1++;
                    else if (request.WorkMode == 2) count2++;
                    else if (request.WorkMode == 3) count3++;
                    else if (request.WorkMode == 4) count4++;
                    else if (request.WorkMode == 5) count5++;
                    else if (request.WorkMode == 6) count6++;
                    else if (request.WorkMode == 7) count7++;
                    else if (request.WorkMode == 8) count8++;
                    UI.Machin requestControl = new UI.Machin(mainWindow, request);
                    requestControl.DataContext = request;
                    parrent1.Children.Add(requestControl);
                    Field1.Visibility = Visibility.Visible;
                    Field11.Visibility = Visibility.Collapsed;
                    Field12.Visibility = Visibility.Collapsed;
                    manufact1.Background = new SolidColorBrush(Colors.PeachPuff);
                    manufact2left.Background = new SolidColorBrush(Colors.Beige);
                    manufact2right.Background = new SolidColorBrush(Colors.Beige);
                    manufact3left.Background = new SolidColorBrush(Colors.Beige);
                    manufact3right.Background = new SolidColorBrush(Colors.Beige);
                }
            }
            else if (manuf2 == "1")
            {
                foreach (var request in mainWindow.logRequests2)
                {
                    count++;
                    if (request.WorkMode == 1) count1++;
                    else if (request.WorkMode == 2) count2++;
                    else if (request.WorkMode == 3) count3++;
                    else if (request.WorkMode == 4) count4++;
                    else if (request.WorkMode == 5) count5++;
                    else if (request.WorkMode == 6) count6++;
                    else if (request.WorkMode == 7) count7++;
                    else if (request.WorkMode == 8) count8++;
                    UI.Machin requestControl = new UI.Machin(mainWindow, request);
                    requestControl.DataContext = request;
                    parrent2.Children.Add(requestControl);
                    Field1.Visibility = Visibility.Collapsed;
                    Field11.Visibility = Visibility.Visible;
                    Field12.Visibility = Visibility.Collapsed;
                    manufact2left.Background = new SolidColorBrush(Colors.PeachPuff);
                    manufact2right.Background = new SolidColorBrush(Colors.PeachPuff);
                    manufact1.Background = new SolidColorBrush(Colors.Beige);
                    manufact3left.Background = new SolidColorBrush(Colors.Beige);
                    manufact3right.Background = new SolidColorBrush(Colors.Beige);
                }
            }
            else if (manuf2 == "2")
            {
                foreach (var request in mainWindow.logRequests3)
                {
                    count++;
                    if (request.WorkMode == 1) count1++;
                    else if (request.WorkMode == 2) count2++;
                    else if (request.WorkMode == 3) count3++;
                    else if (request.WorkMode == 4) count4++;
                    else if (request.WorkMode == 5) count5++;
                    else if (request.WorkMode == 6) count6++;
                    else if (request.WorkMode == 7) count7++;
                    else if (request.WorkMode == 8) count8++;
                    UI.Machin requestControl = new UI.Machin(mainWindow, request);
                    requestControl.DataContext = request;
                    parrent3.Children.Add(requestControl);
                    Field1.Visibility = Visibility.Collapsed;
                    Field11.Visibility = Visibility.Collapsed;
                    Field12.Visibility = Visibility.Visible;
                    manufact3left.Background = new SolidColorBrush(Colors.PeachPuff);
                    manufact3right.Background = new SolidColorBrush(Colors.PeachPuff);
                    manufact1.Background = new SolidColorBrush(Colors.Beige);
                    manufact2left.Background = new SolidColorBrush(Colors.Beige);
                    manufact2right.Background = new SolidColorBrush(Colors.Beige);
                }
            }
            Count.Content = "Кол-во всех в цехе станков: " + count;
            MDI.Content = "Кол-во станков в режиме MDI: " + count1;
            AUTO.Content = "Кол-во станков в режиме AUTO: " + count2;
            STEP.Content = "Кол-во станков в режиме STEP: " + count3;
            MANU.Content = "Кол-во станков в режиме MANU: " + count4;
            MANJ.Content = "Кол-во станков в режиме MANJ: " + count5;
            PROF.Content = "Кол-во станков в режиме PROF: " + count6;
            HOME.Content = "Кол-во станков в режиме HOME: " + count7;
            RESET.Content = "Кол-во станков в режиме RESET: " + count8;
        }

        private void Machi(object sender, RoutedEventArgs e)
        {
            Field1.Visibility = Visibility.Visible;
            Field2.Visibility = Visibility.Collapsed;
        }

        private void State(object sender, RoutedEventArgs e)
        {
            Field1.Visibility = Visibility.Collapsed;
            Field2.Visibility = Visibility.Visible;
        }

        private void Manuf1(object sender, RoutedEventArgs e)
        {
            Field1.Visibility = Visibility.Visible;
            Field11.Visibility = Visibility.Collapsed;
            Field12.Visibility = Visibility.Collapsed;
            if (Field1.Visibility == Visibility.Visible) 
            { 
                manufact1.Background = new SolidColorBrush(Colors.PeachPuff);
                manufact2left.Background = new SolidColorBrush(Colors.Beige);
                manufact2right.Background = new SolidColorBrush(Colors.Beige);
                manufact3left.Background = new SolidColorBrush(Colors.Beige);
                manufact3right.Background = new SolidColorBrush(Colors.Beige);
            }
        }

        private void Manuf2(object sender, RoutedEventArgs e)
        {
            Field1.Visibility = Visibility.Collapsed;
            Field11.Visibility = Visibility.Visible;
            Field12.Visibility = Visibility.Collapsed;
            if (Field11.Visibility == Visibility.Visible) 
            {
                manufact2left.Background = new SolidColorBrush(Colors.PeachPuff);
                manufact2right.Background = new SolidColorBrush(Colors.PeachPuff);
                manufact1.Background = new SolidColorBrush(Colors.Beige);
                manufact3left.Background = new SolidColorBrush(Colors.Beige);
                manufact3right.Background = new SolidColorBrush(Colors.Beige);
            }
        }

        private void Manuf3(object sender, RoutedEventArgs e)
        {
            Field1.Visibility = Visibility.Collapsed;
            Field11.Visibility = Visibility.Collapsed;
            Field12.Visibility = Visibility.Visible;
            if (Field12.Visibility == Visibility.Visible) 
            {
                manufact3left.Background = new SolidColorBrush(Colors.PeachPuff);
                manufact3right.Background = new SolidColorBrush(Colors.PeachPuff);
                manufact1.Background = new SolidColorBrush(Colors.Beige);
                manufact2left.Background = new SolidColorBrush(Colors.Beige);
                manufact2right.Background = new SolidColorBrush(Colors.Beige);
            }
        }
    }
}
