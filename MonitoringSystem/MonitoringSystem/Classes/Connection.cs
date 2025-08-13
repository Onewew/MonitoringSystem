using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonitoringSystem.Classes
{
    public class Connection
    {
        public static DataTable Query(string selectSql)
        {
            DataTable dateTable = new DataTable("dataBase");
            SqlConnection sqlConnection = new SqlConnection("server=DESKTOP-09F1014;Trusted_Connection=Yes;DataBase=SysMachi;User=;PWD=");
            sqlConnection.Open();
            SqlCommand sqlCommand = sqlConnection.CreateCommand();
            sqlCommand.CommandText = selectSql;
            SqlDataAdapter adapter = new SqlDataAdapter(sqlCommand);
            adapter.Fill(dateTable);
            return dateTable;
        }
    }
}
