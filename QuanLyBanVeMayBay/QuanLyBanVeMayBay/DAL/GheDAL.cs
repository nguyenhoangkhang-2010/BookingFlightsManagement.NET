using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace QuanLyBanVeMayBay.DAL
{
    public class GheDAL
    {
        private static GheDAL instance;
        public static GheDAL Instance
        {
            get { if (instance == null) instance = new GheDAL(); return instance; }
            private set { instance = value; }
        }
        private GheDAL() { }

        public DataTable GetDanhSachGhe(string maCB)
        {
            string query = @"
                SELECT G.MAGHE, G.TRANGTHAI, G.MAHANGVE, H.TENHANGVE
                FROM GHE G
                JOIN HANGVE H ON G.MAHANGVE = H.MAHANGVE
                WHERE G.MACHUYENBAY = @MaCB";

            return DataProvider.Instance.ExecuteQuery(query, new object[] { maCB });
        }

        public bool DatGhe(string maCB, string maGhe)
        {
            string query = "UPDATE GHE SET TRANGTHAI = N'Đã đặt' WHERE MACHUYENBAY = @MaCB AND MAGHE = @MaGhe";
            return DataProvider.Instance.ExecuteNonQuery(query, new object[] { maCB, maGhe }) > 0;
        }
    }
}
