using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class DBConnection
    {
        public static DataTable Query(string selectSql)
        {
            DataTable dateTable = new DataTable("dataBase");
            SqlConnection sqlConnection = new SqlConnection("server=student.permaviat.ru;Trusted_Connection=No;DataBase=base1_ISP_21_2_24;User=ISP_21_2_24;PWD=DmRj7m05M#");            //SqlConnection sqlConnection = new SqlConnection("server=DESKTOP-09F1014;Trusted_Connection=Yes;DataBase=SysMachi;");
            sqlConnection.Open();
            SqlCommand sqlCommand = sqlConnection.CreateCommand();
            sqlCommand.CommandText = selectSql;
            SqlDataAdapter adapter = new SqlDataAdapter(sqlCommand);
            adapter.Fill(dateTable);
            return dateTable;
        }
    }
}
