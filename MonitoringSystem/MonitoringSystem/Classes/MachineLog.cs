using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonitoringSystem.Classes
{
    public class MachineLog
    {
        public int MachineID { get; set; }
        public string MachineName { get; set; }

        public int WorkMode { get; set; }
        public int SystemState { get; set; }
        public int MUSP { get; set; }
        public int CONP { get; set; }
        public int ASPEPN { get; set; }
        public int SPEPNREQ { get; set; }
        public int REAZ { get; set; }
        public int COMU { get; set; }
        public int CEFA { get; set; }
        public int SwitchJOG { get; set; }
        public int SwitchSpindle { get; set; }
        public int SwitchFeed { get; set; }
        public int SpindleSpeed { get; set; }
        public int Feed { get; set; }
        public int ProgramName { get; set; }
        public int NumberProgramBlock { get; set; }
        public int ToolNumber { get; set; }
        public int CorrectorToolNumber { get; set; }
        public int MachineDownTime { get; set; }
    }
}
