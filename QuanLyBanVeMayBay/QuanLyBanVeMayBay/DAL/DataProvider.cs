using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyBanVeMayBay.DAL
{
    public class DataProvider
    {
        private static DataProvider instance;
        public static DataProvider Instance
        {
            get { if (instance == null) instance = new DataProvider(); return instance; }
            private set { instance = value; }
        }
        private DataProvider() { }

        private string connectionSTR = @"Data Source=HOANGKHANG\MSSQLSERVER03;Initial Catalog=HETHONGBANVEMAYBAY1;Integrated Security=True;";

        public DataTable ExecuteQuery(string query, object[] parameter = null)
        {
            DataTable data = new DataTable();
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionSTR))
                {
                    connection.Open();
                    SqlCommand command = new SqlCommand(query, connection);

                    if (parameter != null)
                    {
                        char[] splitChars = new char[] { ' ', '\n', '\r', '\t', ',', '(', ')' };
                        string[] listPara = query.Split(splitChars, StringSplitOptions.RemoveEmptyEntries);

                        int i = 0;
                        foreach (string item in listPara)
                        {
                            if (item.StartsWith("@"))
                            {
                                string cleanParam = item.Trim();

                                if (!command.Parameters.Contains(cleanParam) && i < parameter.Length)
                                {
                                    command.Parameters.AddWithValue(cleanParam, parameter[i]);
                                    i++;
                                }
                            }
                        }
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    adapter.Fill(data);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thực thi: " + ex.Message);
            }
            return data;
        }

        public int ExecuteNonQuery(string query, object[] parameter = null)
        {
            int data = 0;
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionSTR))
                {
                    connection.Open();
                    SqlCommand command = new SqlCommand(query, connection);
                    if (parameter != null)
                    {
                        char[] splitChars = new char[] { ' ', '\n', '\r', '\t', ',', '(', ')' };
                        string[] listPara = query.Split(splitChars, StringSplitOptions.RemoveEmptyEntries);

                        int i = 0;
                        foreach (string item in listPara)
                        {
                            if (item.StartsWith("@"))
                            {
                                string cleanParam = item.Trim(); 

                                if (!command.Parameters.Contains(cleanParam) && i < parameter.Length)
                                {
                                    command.Parameters.AddWithValue(cleanParam, parameter[i]);
                                    i++;
                                }
                            }
                        }
                    }
                    data = command.ExecuteNonQuery();
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi thực thi: " + ex.Message); }
            return data;
        }
        private void AddParameters(string query, SqlCommand command, object[] parameter)
        {
            if (parameter != null)
            {
                string[] listPara = query.Split(' ');
                int i = 0;
                foreach (string item in listPara)
                {
                    if (item.Contains('@'))
                    {
                        command.Parameters.AddWithValue(item, parameter[i]);
                        i++;
                    }
                }
            }
        }
        public object ExecuteScalar(string query, object[] parameter = null)
        {
            object data = 0;
            using (SqlConnection connection = new SqlConnection(connectionSTR))
            {
                connection.Open();
                SqlCommand command = new SqlCommand(query, connection);
                AddParameters(query, command, parameter);
                data = command.ExecuteScalar();
                connection.Close();
            }
            return data;
        }
    }
}