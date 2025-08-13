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
using System.Windows.Shapes;

namespace MonitoringSystem.Pages
{
    /// <summary>
    /// Логика взаимодействия для info.xaml
    /// </summary>
    public partial class info : Window
    {
        MachineLog machineLog;
        MainWindow mainWindow;
        List<MachineLog> list = new List<MachineLog>();

        public info(MainWindow mainWindow, MachineLog machineLog)
        {
            InitializeComponent();
            this.machineLog = machineLog;
            this.mainWindow = mainWindow;

            MachineName.Content = "Название станка: " + machineLog.MachineName;

            // Удаляем пробелы из названия станка
            machineLog.MachineName = new string(machineLog.MachineName.Where(c => !char.IsWhiteSpace(c)).ToArray());

            // Определяем группу станков
            var group1 = new HashSet<string> { "Grom1", "Grom2", "Grom3", "Sokl1", "Sokl2", "Sokl3" };
            var group2 = new HashSet<string> { "Bebr1", "Bebr2", "Bebr3", "Ejik1", "Ejik2", "Ejik3" };
            var group3 = new HashSet<string> { "Groza1", "Groza2", "Groza3", "Volk1", "Volk2", "Volk3" };

            // Определяем список для поиска
            IEnumerable<MachineLog> sourceList = null;

            if (group1.Contains(machineLog.MachineName))
                sourceList = mainWindow.logRequests1;
            else if (group2.Contains(machineLog.MachineName))
                sourceList = mainWindow.logRequests2;
            else if (group3.Contains(machineLog.MachineName))
                sourceList = mainWindow.logRequests3;

            // Загружаем данные если список найден
            if (sourceList != null)
            {
                foreach (var item in sourceList.Where(item => machineLog.MachineName == item.MachineName))
                {
                    dg1.Items.Add(item);
                }
            }
        }
    }
}