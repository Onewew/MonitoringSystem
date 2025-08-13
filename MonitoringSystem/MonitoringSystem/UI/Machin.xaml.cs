using MonitoringSystem.Classes;
using MonitoringSystem.Pages;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MonitoringSystem.UI
{
    /// <summary>
    /// Логика взаимодействия для Machin.xaml
    /// </summary>
    public partial class Machin : UserControl
    {
        MainWindow mainWindow;
        MachineLog machineLog;
        public Machin(MainWindow mainWindow, MachineLog machineLog)
        {
            InitializeComponent();
            this.mainWindow = mainWindow;
            this.machineLog = machineLog;
            LoadItemsRequest();
        }

        public void LoadItemsRequest()
        {
            Number.Content = "Станок " + machineLog.MachineName;
            StartDate.Content = "Нагрузка: " + machineLog.SystemState;
            EndDate.Content = "Статус: " + machineLog.WorkMode;
            Equipment.Content = "Время работы: " + machineLog.MachineDownTime;
            TypeProblem.Content = "Название шпинделя: " + machineLog.ToolNumber;
            Description.Content = "Скорость шпинделя: " + machineLog.SpindleSpeed;
            Client.Content = "Название программы: " + machineLog.ProgramName;
            if (machineLog.WorkMode == 1) { state.Content = "Состояние: MDI"; Card.Background = new SolidColorBrush(Colors.Red); }
            else if (machineLog.WorkMode == 2) { state.Content = "Состояние: AUTO"; Card.Background = new SolidColorBrush(Colors.Yellow); }
            else if (machineLog.WorkMode == 3) { state.Content = "Состояние: STEP"; Card.Background = new SolidColorBrush(Colors.SkyBlue); }
            else if (machineLog.WorkMode == 4) { state.Content = "Состояние: MANU"; Card.Background = new SolidColorBrush(Colors.Green); }
            else if (machineLog.WorkMode == 5) { state.Content = "Состояние: MANJ"; Card.Background = new SolidColorBrush(Colors.Orange); }
            else if (machineLog.WorkMode == 6) { state.Content = "Состояние: PROF"; Card.Background = new SolidColorBrush(Colors.Purple); }
            else if (machineLog.WorkMode == 7) { state.Content = "Состояние: HOME"; Card.Background = new SolidColorBrush(Colors.Gray); }
            else state.Content = "Состояние: RESET";
        }

        private void Report(object sender, RoutedEventArgs e)
        {
            try
            {
                CreatePDF.CreatePDFs(machineLog.MachineName.ToString(), machineLog.SystemState.ToString(), machineLog.WorkMode.ToString(), machineLog.MachineDownTime.ToString(), machineLog.ToolNumber.ToString(), machineLog.SpindleSpeed.ToString(), machineLog.ProgramName.ToString());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void OpenStat(object sender, RoutedEventArgs e)
        {
            info newinfo = new info(mainWindow, machineLog);
            newinfo.Show();
        }
    }
}
