using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyBanVeMayBay.DAL
{
    public class KhuyenMaiDAL
    {
        private static KhuyenMaiDAL instance;
        public static KhuyenMaiDAL Instance
        {
            get { if (instance == null) instance = new KhuyenMaiDAL(); return instance; }
            private set { instance = value; }
        }
        private KhuyenMaiDAL() { }
        public DataTable GetListKhuyenMai()
        {
            string query = "SELECT ID, MOTA, GIATRI, DIEUKIEN FROM KHUYENMAI";
            return DataProvider.Instance.ExecuteQuery(query);
        }
        public DataTable GetKhuyenMaiByID(string id)
        {
            string query = "SELECT * FROM KHUYENMAI WHERE ID = @id";
            return DataProvider.Instance.ExecuteQuery(query, new object[] { id });
        }

        public bool ThemKhuyenMai(string id, string moTa, double giaTri, double dieuKien)
        {
            string query = "INSERT INTO KHUYENMAI (ID, MOTA, GIATRI, DIEUKIEN) VALUES (@id, @mota, @giatri, @dieukien)";

            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { id, moTa, giaTri, dieuKien });

            return result > 0;
        }

        public bool SuaKhuyenMai(string id, string moTa, double giaTri, double dieuKien)
        {
            string query = "UPDATE KHUYENMAI SET MOTA = @mota, GIATRI = @giatri, DIEUKIEN = @dieukien WHERE ID = @id";

            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { moTa, giaTri, dieuKien, id });

            return result > 0;
        }

        public bool XoaKhuyenMai(string id)
        {
            string query = "DELETE FROM KHUYENMAI WHERE ID = @id";

            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { id });

            return result > 0;
        }
    }
}