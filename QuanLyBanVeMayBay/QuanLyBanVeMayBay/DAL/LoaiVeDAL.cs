using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyBanVeMayBay.DAL
{
    public class LoaiVeDAL
    {
        private static LoaiVeDAL instance;
        public static LoaiVeDAL Instance
        {
            get { if (instance == null) instance = new LoaiVeDAL(); return instance; }
            private set { instance = value; }
        }
        private LoaiVeDAL() { }
        private string connectionSTR = @"Data Source=HOANGKHANG\MSSQLSERVER03;Initial Catalog=HETHONGBANVEMAYBAY1;Integrated Security=True;";
        public DataTable LoadLoaiVe()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionSTR))
            {
                string query = "SELECT * FROM LOAIVE";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.Fill(dt);
            }
            return dt;
        }
        public bool InsertLoaiVe(string maLoaiVe, string tenLoaiVe, decimal giaTien)
        {
            using (SqlConnection conn = new SqlConnection(connectionSTR))
            {
                string query = "INSERT INTO LOAIVE(MALOAIVE, TELOAIVE, GIATIEN) VALUES(@ma, @ten, @gia)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ma", maLoaiVe);
                cmd.Parameters.AddWithValue("@ten", tenLoaiVe);
                cmd.Parameters.AddWithValue("@gia", giaTien);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool UpdateLoaiVe(string maLoaiVe, string tenLoaiVe, decimal giaTien)
        {
            using (SqlConnection conn = new SqlConnection(connectionSTR))
            {
                string query = "UPDATE LOAIVE SET TELOAIVE=@ten, GIATIEN=@gia WHERE MALOAIVE=@ma";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ma", maLoaiVe);
                cmd.Parameters.AddWithValue("@ten", tenLoaiVe);
                cmd.Parameters.AddWithValue("@gia", giaTien);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool DeleteLoaiVe(string maLoaiVe)
        {
            using (SqlConnection conn = new SqlConnection(connectionSTR))
            {
                string query = "DELETE FROM LOAIVE WHERE MALOAIVE=@ma";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ma", maLoaiVe);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
