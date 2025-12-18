using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyBanVeMayBay.DAL
{
    public class HangVeDAL
    {
        private static HangVeDAL instance;
        public static HangVeDAL Instance
        {
            get { if (instance == null) instance = new HangVeDAL(); return instance; }
            private set { instance = value; }
        }
        private HangVeDAL() { }
        private string connectionSTR = @"Data Source=HOANGKHANG\MSSQLSERVER03;Initial Catalog=HETHONGBANVEMAYBAY1;Integrated Security=True;";
        public DataTable LoadHangVe()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionSTR))
            {
                string query = "SELECT * FROM HANGVE";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.Fill(dt);
            }
            return dt;
        }
        public bool InsertHangVe(string maHangVe, string tenHangVe, int soLuong, decimal giaTien)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionSTR))
                {
                    string query = "INSERT INTO HANGVE (MAHANGVE, TENHANGVE, SOLUONG, GIATIEN) VALUES (@ma, @ten, @sl, @gia)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ma", maHangVe);
                    cmd.Parameters.AddWithValue("@ten", tenHangVe);
                    cmd.Parameters.AddWithValue("@sl", soLuong);
                    cmd.Parameters.AddWithValue("@gia", giaTien);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
        public bool UpdateHangVe(string maHangVe, string tenHangVe, int soLuong, decimal giaTien)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionSTR))
                {
                    string query = "UPDATE HANGVE SET TENHANGVE=@ten, SOLUONG=@sl, GIATIEN=@gia WHERE MAHANGVE=@ma";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ma", maHangVe);
                    cmd.Parameters.AddWithValue("@ten", tenHangVe);
                    cmd.Parameters.AddWithValue("@sl", soLuong);
                    cmd.Parameters.AddWithValue("@gia", giaTien);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
        public bool DeleteHangVe(string maHangVe)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionSTR))
                {
                    string query = "DELETE FROM HANGVE WHERE MAHANGVE=@ma";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ma", maHangVe);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
        public bool ResetHangVe()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionSTR))
                {
                    string query = "DELETE FROM HANGVE";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
