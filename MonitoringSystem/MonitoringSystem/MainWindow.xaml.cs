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
using System.Data.SqlClient;
using System.Data;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Org.BouncyCastle.Asn1.Ocsp;
using MonitoringSystem.Classes;
using System.Drawing.Drawing2D;

namespace MonitoringSystem
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            OpenPages(new Pages.Login(this));
        }

        public List<MachineLog> logRequests1 = new List<MachineLog>();
        public List<MachineLog> logRequests2 = new List<MachineLog>();
        public List<MachineLog> logRequests3 = new List<MachineLog>();
        public List<Users> userRequest = new List<Users>();
        public void LoadLog1()
        {
            try
            {
                    try
                    {
                        logRequests1.Clear();
                        DataTable log = Connection.Query($"SELECT * FROM Manufactory1;");
                        foreach (DataRow row in log.Rows)
                        {
                            MachineLog request = new MachineLog
                            {
                                MachineID = Convert.ToInt32(row["MachineID"]),
                                MachineName = row["MachineName"].ToString(),
                                WorkMode = Convert.ToInt32(row["WorkMode"]),
                                SystemState = Convert.ToInt32(row["SystemState"]),
                                MUSP = Convert.ToInt32(row["MUSP"]),
                                CONP = Convert.ToInt32(row["CONP"]),
                                ASPEPN = Convert.ToInt32(row["ASPEPN"]),
                                SPEPNREQ = Convert.ToInt32(row["SPEPNREQ"]),
                                REAZ = Convert.ToInt32(row["REAZ"]),
                                COMU = Convert.ToInt32(row["COMU"]),
                                CEFA = Convert.ToInt32(row["CEFA"]),
                                SwitchJOG = Convert.ToInt32(row["SwitchJOG"]),
                                SwitchSpindle = Convert.ToInt32(row["SwitchSpindle"]),
                                SwitchFeed = Convert.ToInt32(row["SwitchFeed"]),
                                SpindleSpeed = Convert.ToInt32(row["SpindleSpeed"]),
                                Feed = Convert.ToInt32(row["Feed"]),
                                ProgramName = Convert.ToInt32(row["ProgramName"]),
                                NumberProgramBlock = Convert.ToInt32(row["NumberProgramBlock"]),
                                ToolNumber = Convert.ToInt32(row["ToolNumber"]),
                                CorrectorToolNumber = Convert.ToInt32(row["CorrectorToolNumber"]),
                                MachineDownTime = Convert.ToInt32(row["MachineDownTime"])
                                
                            };
                            logRequests1.Add(request);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void LoadLog2()
        {
            try
            {
                try
                {
                    logRequests2.Clear();
                    DataTable log = Connection.Query($"SELECT * FROM Manufactory2;");
                    foreach (DataRow row in log.Rows)
                    {
                        MachineLog request = new MachineLog
                        {
                            MachineID = Convert.ToInt32(row["MachineID"]),
                            MachineName = row["MachineName"].ToString(),
                            WorkMode = Convert.ToInt32(row["WorkMode"]),
                            SystemState = Convert.ToInt32(row["SystemState"]),
                            MUSP = Convert.ToInt32(row["MUSP"]),
                            CONP = Convert.ToInt32(row["CONP"]),
                            ASPEPN = Convert.ToInt32(row["ASPEPN"]),
                            SPEPNREQ = Convert.ToInt32(row["SPEPNREQ"]),
                            REAZ = Convert.ToInt32(row["REAZ"]),
                            COMU = Convert.ToInt32(row["COMU"]),
                            CEFA = Convert.ToInt32(row["CEFA"]),
                            SwitchJOG = Convert.ToInt32(row["SwitchJOG"]),
                            SwitchSpindle = Convert.ToInt32(row["SwitchSpindle"]),
                            SwitchFeed = Convert.ToInt32(row["SwitchFeed"]),
                            SpindleSpeed = Convert.ToInt32(row["SpindleSpeed"]),
                            Feed = Convert.ToInt32(row["Feed"]),
                            ProgramName = Convert.ToInt32(row["ProgramName"]),
                            NumberProgramBlock = Convert.ToInt32(row["NumberProgramBlock"]),
                            ToolNumber = Convert.ToInt32(row["ToolNumber"]),
                            CorrectorToolNumber = Convert.ToInt32(row["CorrectorToolNumber"]),
                            MachineDownTime = Convert.ToInt32(row["MachineDownTime"])
                        };
                        logRequests2.Add(request);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void LoadLog3()
        {
            try
            {
                try
                {
                    logRequests3.Clear();
                    DataTable log = Connection.Query($"SELECT * FROM Manufactory3;");
                    foreach (DataRow row in log.Rows)
                    {
                        MachineLog request = new MachineLog
                        {
                            MachineID = Convert.ToInt32(row["MachineID"]),
                            MachineName = row["MachineName"].ToString(),
                            WorkMode = Convert.ToInt32(row["WorkMode"]),
                            SystemState = Convert.ToInt32(row["SystemState"]),
                            MUSP = Convert.ToInt32(row["MUSP"]),
                            CONP = Convert.ToInt32(row["CONP"]),
                            ASPEPN = Convert.ToInt32(row["ASPEPN"]),
                            SPEPNREQ = Convert.ToInt32(row["SPEPNREQ"]),
                            REAZ = Convert.ToInt32(row["REAZ"]),
                            COMU = Convert.ToInt32(row["COMU"]),
                            CEFA = Convert.ToInt32(row["CEFA"]),
                            SwitchJOG = Convert.ToInt32(row["SwitchJOG"]),
                            SwitchSpindle = Convert.ToInt32(row["SwitchSpindle"]),
                            SwitchFeed = Convert.ToInt32(row["SwitchFeed"]),
                            SpindleSpeed = Convert.ToInt32(row["SpindleSpeed"]),
                            Feed = Convert.ToInt32(row["Feed"]),
                            ProgramName = Convert.ToInt32(row["ProgramName"]),
                            NumberProgramBlock = Convert.ToInt32(row["NumberProgramBlock"]),
                            ToolNumber = Convert.ToInt32(row["ToolNumber"]),
                            CorrectorToolNumber = Convert.ToInt32(row["CorrectorToolNumber"]),
                            MachineDownTime = Convert.ToInt32(row["MachineDownTime"])
                        };
                        logRequests3.Add(request);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void LoadUser()
        {
            try
            {
                try
                {
                    userRequest.Clear();
                    DataTable log = Connection.Query($"SELECT * FROM Users;");
                    foreach (DataRow row in log.Rows)
                    {
                        Users request = new Users
                        {
                            Id = Convert.ToInt32(row["ID"]),
                            FIO = row["Name"].ToString() + " " + row["Surname"].ToString() + " " + row["Patronymic"].ToString(),
                            Login = row["Login"].ToString(),
                            Password = row["Password"].ToString(),
                            Role = row["Role"].ToString(),
                            Manufactory1 = row["Manufactory1"].ToString(),
                            Manufactory2 = row["Manufactory2"].ToString(),
                        };
                        userRequest.Add(request);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void OpenPages(Page _pages)
        {
            DoubleAnimation opgrid = new DoubleAnimation();
            opgrid.From = 1;
            opgrid.To = 0;
            opgrid.Duration = TimeSpan.FromSeconds(0.1);
            opgrid.Completed += delegate
            {
                frame.Navigate(_pages);
                DoubleAnimation opgrid2 = new DoubleAnimation();
                opgrid2.From = 0;
                opgrid2.To = 1;
                opgrid2.Duration = TimeSpan.FromSeconds(0.1);
                frame.BeginAnimation(Frame.OpacityProperty, opgrid2);
            };
            frame.BeginAnimation(Frame.OpacityProperty, opgrid);
        }
    }
}
