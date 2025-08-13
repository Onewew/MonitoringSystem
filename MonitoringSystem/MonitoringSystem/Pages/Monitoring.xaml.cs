using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;
using System.Security.Cryptography;
using System.Data.Common;
using System.Windows.Markup;
using MonitoringSystem.Classes;
using System.Runtime.CompilerServices;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Asn1.Ocsp;
using System.Collections.ObjectModel;
using System.Windows.Media.Media3D;

using DataVis = System.Windows.Forms.DataVisualization;

namespace MonitoringSystem.Pages
{
    /// <summary>
    /// Логика взаимодействия для Monitoring.xaml
    /// </summary>
    public partial class Monitoring : Page
    {
        ////////MainWindow mainWindow;
        ////////MachineLog machineLog;
        ////////byte[] key = Encoding.UTF8.GetBytes("MySecretKey12345");
        ////////byte[] iv = Encoding.UTF8.GetBytes("MyInitialization");

        ////////string filePath = "U:\\Download\\ConsoleApp1\\moncfg.txt";
        ////////List<MachineLog> list = new List<MachineLog>();

        ////////public Monitoring(MainWindow mainWindow/*, MachineLog machineLog*/)
        ////////{
        ////////    InitializeComponent();
        ////////    this.mainWindow = mainWindow;
        ////////    this.machineLog = machineLog;
        ////////    //LoadLog();
        ////////    mainWindow.LoadLog1();
        ////////    LoadList();
        ////////    //string fileName = "moncfg.txt";
        ////////    //string searchDirectory = @"U:\";
        ////////    Chart.Series[0].Points.Add(3.0).AxisLabel = "data";
        ////////}



        ////////public List<MachineLog> requests = new List<MachineLog>();
        ////////public ObservableCollection<Request> userRequests;

        ////////private void Exit(object sender, RoutedEventArgs e)
        ////////{
        ////////    mainWindow.frame.Navigate(new AdminPage(mainWindow));
        ////////    //this.mainWindow.Close();
        ////////}
        MainWindow mainWindow;
        MachineLog machineLog;
        byte[] key = Encoding.UTF8.GetBytes("MySecretKey12345");
        byte[] iv = Encoding.UTF8.GetBytes("MyInitialization");

        string filePath = "U:\\Download\\ConsoleApp1\\moncfg.txt";
        List<MachineLog> list = new List<MachineLog>();

        public Monitoring(MainWindow mainWindow/*, MachineLog machineLog*/)
        {
            InitializeComponent();
            this.mainWindow = mainWindow;
            this.machineLog = machineLog;

            mainWindow.LoadLog1();
            mainWindow.LoadLog2();
            mainWindow.LoadLog3();
            LoadList();
            UpdateChart();
            UpdateStatistics();
        }

        public List<MachineLog> requests = new List<MachineLog>();
        public ObservableCollection<Request> userRequests;

        private void Exit(object sender, RoutedEventArgs e)
        {
            mainWindow.frame.Navigate(new AdminPage(mainWindow));
        }

        public void LoadList()
        {
            // Очищаем существующие данные
            Chart.Series[0].Points.Clear();

            // Подсчитываем количество WorkMode для всех списков
            Dictionary<int, int> workModeCount = new Dictionary<int, int>();

            // Добавляем данные из logRequests1
            foreach (var item in mainWindow.logRequests1)
            {
                if (workModeCount.ContainsKey(item.WorkMode))
                    workModeCount[item.WorkMode]++;
                else
                    workModeCount[item.WorkMode] = 1;
            }

            // Добавляем данные из logRequests2
            foreach (var item in mainWindow.logRequests2)
            {
                if (workModeCount.ContainsKey(item.WorkMode))
                    workModeCount[item.WorkMode]++;
                else
                    workModeCount[item.WorkMode] = 1;
            }

            // Добавляем данные из logRequests3
            foreach (var item in mainWindow.logRequests3)
            {
                if (workModeCount.ContainsKey(item.WorkMode))
                    workModeCount[item.WorkMode]++;
                else
                    workModeCount[item.WorkMode] = 1;
            }

            // Заполняем график с преобразованием чисел в текст
            foreach (var kvp in workModeCount)
            {
                string workModeText = GetWorkModeText(kvp.Key);
                var point = new System.Windows.Forms.DataVisualization.Charting.DataPoint();
                point.YValues = new double[] { kvp.Value };
                point.LegendText = $"{workModeText} ({kvp.Key})";
                point.ToolTip = $"{workModeText}: {kvp.Value} записей";
                Chart.Series[0].Points.Add(point);
            }

            // Настройка внешнего вида графика
            Chart.Series[0].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            Chart.Series[0].Label = "#VALY";
            Chart.Series[0].LabelFormat = "{0} ({1:P1})";

            // Очищаем легенды перед добавлением новой
            Chart.Legends.Clear();
            var legend = new System.Windows.Forms.DataVisualization.Charting.Legend("Legend1");
            Chart.Legends.Add(legend);
            Chart.Series[0].Legend = "Legend1";
        }

        private string GetWorkModeText(int workMode)
        {
            switch (workMode)
            {
                case 1: return "MDI";
                case 2: return "AUTO";
                case 3: return "STEP";
                case 4: return "MANU";
                case 5: return "MANJ";
                case 6: return "PROF";
                case 7: return "HOME";
                default: return "RESET";
            }
        }

        private void UpdateStatistics()
        {
            // Подсчитываем статистику
            Dictionary<int, int> workModeCount = new Dictionary<int, int>();

            // Добавляем данные из всех списков
            foreach (var item in mainWindow.logRequests1)
            {
                if (workModeCount.ContainsKey(item.WorkMode))
                    workModeCount[item.WorkMode]++;
                else
                    workModeCount[item.WorkMode] = 1;
            }

            foreach (var item in mainWindow.logRequests2)
            {
                if (workModeCount.ContainsKey(item.WorkMode))
                    workModeCount[item.WorkMode]++;
                else
                    workModeCount[item.WorkMode] = 1;
            }

            foreach (var item in mainWindow.logRequests3)
            {
                if (workModeCount.ContainsKey(item.WorkMode))
                    workModeCount[item.WorkMode]++;
                else
                    workModeCount[item.WorkMode] = 1;
            }

            // Отображаем статистику с преобразованием чисел в текст
            StringBuilder stats = new StringBuilder();
            foreach (var kvp in workModeCount.OrderBy(x => x.Key))
            {
                string workModeText = GetWorkModeText(kvp.Key);
                stats.AppendLine($"{workModeText} ({kvp.Key}): {kvp.Value} записей");
            }

            StatsTextBlock.Text = stats.ToString();
        }

        public void UpdateChart()
        {
            // Вызываем LoadList для обновления данных
            LoadList();
        }

        private void Create_PDF(object sender, RoutedEventArgs e)
        {
                
        }

        //public void LoadLog()
        //{
        //    using (StreamReader reader = new StreamReader("encrypted.txt"))
        //    {
        //        using (StreamWriter decodedWriter = new StreamWriter("decoded.txt"))
        //        {
        //            string line;
        //            while ((line = reader.ReadLine()) != null)
        //            {
        //                byte[] decodedBytes = Convert.FromBase64String(line);
        //                string decodedData = Decrypt(decodedBytes, key, iv);

                        
        //                //string insertSql = $"INSERT INTO DecodedData (Data) VALUES ('{data}')";
        //                //Connection.Query(insertSql);

        //                //SaveToDatabase(decodedData);
        //            }

        //        }
        //    }
        //}

        //public static string Decrypt(byte[] encryptedBytes, byte[] key, byte[] iv)
        //{
        //    string decryptedText;

        //    using (AesCryptoServiceProvider aesProvider = new AesCryptoServiceProvider())
        //    {
        //        aesProvider.Key = key;
        //        aesProvider.IV = iv;

        //        ICryptoTransform decryptor = aesProvider.CreateDecryptor(aesProvider.Key, aesProvider.IV);

        //        using (MemoryStream memoryStream = new MemoryStream(encryptedBytes))
        //        {
        //            using (CryptoStream cryptoStream = new CryptoStream(memoryStream, decryptor, CryptoStreamMode.Read))
        //            {
        //                using (StreamReader streamReader = new StreamReader(cryptoStream))
        //                {
        //                    decryptedText = streamReader.ReadToEnd();
        //                    Console.WriteLine(decryptedText);
        //                }
        //            }
        //        }
        //    }

        //    return decryptedText;
        //}

        ////string plainText = "Hello, world!";
        //    byte[] key = Encoding.UTF8.GetBytes("MySecretKey12345");
        //    byte[] iv = Encoding.UTF8.GetBytes("MyInitialization");

        //    //string fileName = "moncfg.txt";
        //    //string searchDirectory = @"U:\";
        //    string filePath = "U:\\Download\\ConsoleApp1\\moncfg.txt";
        //    //U:\Download\ConsoleApp1

        //    //string filePath = FindFile(searchDirectory, fileName);

        //    if (!string.IsNullOrEmpty(filePath))
        //    {
        //        Console.WriteLine($"Файл найден: {filePath}");
        //    }
        //    else
        //    {
        //        Console.WriteLine("Файл не найден.");
        //        return;
        //    }
        //    //byte[] encryptedBytes;
        //    //byte[] encryptedBytes = Encrypt(plainText, key, iv);
        //    //string decryptedText = Decrypt(encryptedBytes, key, iv);

        //    //try
        //    //{
        //    //    using (StreamWriter writer = new StreamWriter("encrypted.txt", false))
        //    //    {
        //    //        writer.Write(Convert.ToBase64String(encryptedBytes));
        //    //    }
        //    //}
        //    //catch (IOException ex)
        //    //{
        //    //    Console.WriteLine($"Ошибка доступа к файлу: {ex.Message}");
        //    //    return;
        //    //}
        //    //catch (Exception ex)
        //    //{
        //    //    Console.WriteLine($"Произошла ошибка: {ex.Message}");
        //    //    return;
        //    //}
        //    try
        //    {
        //        string[] lines = File.ReadAllLines(filePath);

        //        using (StreamWriter writer = new StreamWriter("encrypted.txt", false))
        //        {
        //            foreach (string line in lines)
        //            {
        //                byte[] encryptedBytes = Encrypt(line, key, iv);
        //                writer.WriteLine(Convert.ToBase64String(encryptedBytes));
        //            }
        //        }

        //        Console.WriteLine("Шифрование файла выполнено успешно.");

        //        using (StreamReader reader = new StreamReader("encrypted.txt"))
        //        {
        //            using (StreamWriter decodedWriter = new StreamWriter("decoded.txt"))
        //            {
        //                string line;
        //                while ((line = reader.ReadLine()) != null)
        //                {
        //                    byte[] decodedBytes = Convert.FromBase64String(line);
        //                    string decodedData = Decrypt(decodedBytes, key, iv);
        //                    decodedWriter.WriteLine(decodedData);

        //                    //SaveToDatabase(decodedData);
        //                }
        //            }
        //        }

        //        //string encodedData = File.ReadAllText("encrypted.txt");

        //        //// Декодирование данных
        //        //byte[] decodedBytes = Convert.FromBase64String(encodedData);
        //        //string decodedData = Decrypt(decodedBytes, key, iv);

        //        //// Сохранение расшифрованных данных в файл
        //        //File.WriteAllText("decoded.txt", decodedData);

        //        Console.WriteLine("Декодирование и сохранение файла выполнено успешно.");
        //    }
        //    catch (IOException ex)
        //    {
        //        Console.WriteLine($"Ошибка доступа к файлу: {ex.Message}");
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Произошла ошибка: {ex.Message}");
        //    }

        //    //Console.WriteLine("Original text: " + plainText);
        //    //Console.WriteLine("Encrypted Text: " + Convert.ToBase64String(encryptedBytes));
        //    //Console.WriteLine("Decrypted Text: " + decryptedText);
        //    Console.Write("Нажмите любую клавишу для выхода...");
        //    Console.ReadKey();
        //}

        //public static byte[] Encrypt(string plainText, byte[] key, byte[] iv)
        //{
        //    byte[] encryptedBytes;

        //    using (AesCryptoServiceProvider aesProvider = new AesCryptoServiceProvider())
        //    {
        //        aesProvider.Key = key;
        //        aesProvider.IV = iv;

        //        ICryptoTransform encryptor = aesProvider.CreateEncryptor(aesProvider.Key, aesProvider.IV);

        //        byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);

        //        using (MemoryStream memoryStream = new MemoryStream())
        //        {
        //            using (CryptoStream cryptoStream = new CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write))
        //            {
        //                cryptoStream.Write(plainBytes, 0, plainBytes.Length);
        //                cryptoStream.FlushFinalBlock();
        //            }

        //            encryptedBytes = memoryStream.ToArray();
        //        }
        //    }

        //    return encryptedBytes;
        //}

        //static void SaveToDatabase(string data)
        //{
        //    string insertSql = $"INSERT INTO DecodedData (Data) VALUES ('{data}')";

        //    DBConnection.Query(insertSql);
        //}

        //static string FindFile(string searchDirectory, string fileName)
        //{
        //    try
        //    {
        //        string[] files = Directory.GetFiles(searchDirectory, fileName, SearchOption.AllDirectories);

        //        if (files.Length > 0)
        //        {
        //            return files[0];
        //        }
        //    }
        //    catch (UnauthorizedAccessException)
        //    {
        //        Console.WriteLine($"Ошибка доступа к директории: {searchDirectory}");
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Ошибка при поиске файла: {ex.Message}");
        //    }

        //    return null;
        //}

        //public static string Decrypt(byte[] encryptedBytes, byte[] key, byte[] iv)
        //{
        //    string decryptedText;

        //    using (AesCryptoServiceProvider aesProvider = new AesCryptoServiceProvider())
        //    {
        //        aesProvider.Key = key;
        //        aesProvider.IV = iv;

        //        ICryptoTransform decryptor = aesProvider.CreateDecryptor(aesProvider.Key, aesProvider.IV);

        //        using (MemoryStream memoryStream = new MemoryStream(encryptedBytes))
        //        {
        //            using (CryptoStream cryptoStream = new CryptoStream(memoryStream, decryptor, CryptoStreamMode.Read))
        //            {
        //                using (StreamReader streamReader = new StreamReader(cryptoStream))
        //                {
        //                    decryptedText = streamReader.ReadToEnd();
        //                    Console.WriteLine(decryptedText);
        //                }
        //            }
        //        }
        //    }

        //    return decryptedText;
        //}
    }
}
