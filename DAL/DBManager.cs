using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DBManager
    {
        SqlConnection connection;
        SqlCommand cmd;
        DataTable dt;
        SqlDataAdapter adapter;

        public DBManager()
        {
            connection = new SqlConnection("Data Source=MAHMOUD-HISHAM\\SQLEXPRESS;Initial Catalog=Cafeteria_DB;Integrated Security=True;Trust Server Certificate=True");
            cmd = new SqlCommand("", connection);
        }

        // Select Query
        public DataTable GetAllTable(string cmdText)
        {
            cmd.Parameters.Clear();
            cmd.CommandText = cmdText;
            dt = new DataTable();
            adapter = new SqlDataAdapter(cmd);
            adapter.Fill(dt);
            return dt;

        }

        //Insert , Update, Delete
        public int ExecutionNonQuery(string cmdText)
        {
            cmd.Parameters.Clear();
            cmd.CommandText = cmdText;
            int rowsAffected = 0;
            if(connection.State == ConnectionState.Closed)
            {
                connection.Open();
                rowsAffected = cmd.ExecuteNonQuery();
                connection.Close();
            }
            
            
            return rowsAffected;
        }

        public object ExecuteScalar(string cmdText)
        {
            cmd.Parameters.Clear();
            cmd.CommandText = cmdText;
            object result = 0;
            if (connection.State == ConnectionState.Closed)
            {
                connection.Open();
                result = cmd.ExecuteScalar();
                connection.Close();
            }
            return result;
        }

    }
}
