using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyBanVeMayBay.DAL
{
    public class TuyenBayDAL
    {
        private static TuyenBayDAL instance;
        public static TuyenBayDAL Instance
        {
            get { if (instance == null) instance = new TuyenBayDAL(); return instance; }
            private set { instance = value; }
        }
        private TuyenBayDAL() { }
        private string connectionSTR = @"Data Source=HOANGKHANG\MSSQLSERVER03;Initial Catalog=HETHONGBANVEMAYBAY1;Integrated Security=True;";
        public DataTable LoadTuyenBay()
        {
            string query = @"SELECT TB.MATUYENBAY, SB1.TENSANBAY AS SanBayDi, SB2.TENSANBAY AS SanBayDen
                             FROM TUYENBAY TB
                             JOIN SANBAY SB1 ON TB.MASANBAY_DI = SB1.MASANBAY
                             JOIN SANBAY SB2 ON TB.MASANBAY_DEN = SB2.MASANBAY";
            return DataProvider.Instance.ExecuteQuery(query);
        }

        public bool ThemTuyenBay(string maTuyen, string sanBayDi, string sanBayDen)
        {
            string query = "INSERT INTO TUYENBAY (MATUYENBAY, MASANBAYDI, MASANBAYDEN) VALUES (@MaTuyen, @SanBayDi, @SanBayDen)";
            return DataProvider.Instance.ExecuteNonQuery(query, new object[] { maTuyen, sanBayDi, sanBayDen }) > 0;
        }

        public bool SuaTuyenBay(string maTuyen, string sanBayDi, string sanBayDen)
        {
            string query = "UPDATE TUYENBAY SET MASANBAYDI = @SanBayDi, MASANBAYDEN = @SanBayDen WHERE MATUYENBAY = @MaTuyen";
            return DataProvider.Instance.ExecuteNonQuery(query, new object[] { sanBayDi, sanBayDen, maTuyen }) > 0;
        }

        public bool XoaTuyenBay(string maTuyen)
        {
            string query = "DELETE FROM TUYENBAY WHERE MATUYENBAY = @MaTuyen";
            return DataProvider.Instance.ExecuteNonQuery(query, new object[] { maTuyen }) > 0;
        }
        public DataTable LoadDanhSachTuyenBay()
        {
            string query = "SELECT * FROM TUYENBAY";
            return DataProvider.Instance.ExecuteQuery(query);
        }
    }
}
