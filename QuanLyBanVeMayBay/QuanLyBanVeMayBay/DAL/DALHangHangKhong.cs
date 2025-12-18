using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyBanVeMayBay.DAL
{
    public class DALHangHangKhong
    {
        private static DALHangHangKhong instance;
        public static DALHangHangKhong Instance
        {
            get { if (instance == null) instance = new DALHangHangKhong(); return instance; }
            private set { instance = value; }
        }
        private DALHangHangKhong() { }
        private string connectionSTR = @"Data Source=HOANGKHANG\MSSQLSERVER03;Initial Catalog=HETHONGBANVEMAYBAY1;Integrated Security=True;";
        public DataTable LoadHangHangKhong()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionSTR))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT * FROM HANGHANGKHONG";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    da.Fill(dt);
                }
                catch (Exception ex)
                {
                    throw new Exception("Lỗi khi load dữ liệu: " + ex.Message);
                }
            }
            return dt;
        }

        public bool ThemHang(string maHang, string tenHang)
        {
            using (SqlConnection conn = new SqlConnection(connectionSTR))
            {
                try
                {
                    conn.Open();
                    string query = "INSERT INTO HANGHANGKHONG(MAHANG, TENHANG) VALUES(@ma, @ten)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ma", maHang);
                    cmd.Parameters.AddWithValue("@ten", tenHang ?? (object)DBNull.Value);
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch
                {
                    return false;
                }
            }
        }

        public bool SuaHang(string maHang, string tenHang)
        {
            using (SqlConnection conn = new SqlConnection(connectionSTR))
            {
                try
                {
                    conn.Open();
                    string query = "UPDATE HANGHANGKHONG SET TENHANG=@ten WHERE MAHANG=@ma";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ma", maHang);
                    cmd.Parameters.AddWithValue("@ten", tenHang ?? (object)DBNull.Value);
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch
                {
                    return false;
                }
            }
        }

        public bool XoaHang(string maHang)
        {
            using (SqlConnection conn = new SqlConnection(connectionSTR))
            {
                try
                {
                    conn.Open();
                    string query = "DELETE FROM HANGHANGKHONG WHERE MAHANG=@ma";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ma", maHang);
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch
                {
                    return false;
                }
            }
        }

        public DataTable ResetHang()
        {
            return LoadHangHangKhong();
        }
    }
}