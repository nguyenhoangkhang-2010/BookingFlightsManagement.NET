using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace QuanLyBanVeMayBay.DAL
{
    public class SanBayDAL
    {
        private static SanBayDAL instance;
        public static SanBayDAL Instance
        {
            get { if (instance == null) instance = new SanBayDAL(); return instance; }
            private set { instance = value; }
        }
        private SanBayDAL() { }

        public DataTable GetListSanBay() { return DataProvider.Instance.ExecuteQuery("SELECT * FROM SANBAY"); }

        public DataTable GetSanBayDen(string maDi)
        {
            string query = "SELECT SB.* FROM SANBAY SB JOIN TUYENBAY TB ON SB.MASANBAY = TB.MASANBAYDEN WHERE TB.MASANBAYDI = '" + maDi + "'";
            return DataProvider.Instance.ExecuteQuery(query);
        }
        public bool ThemSanBay(string ma, string ten, string tp, string nuoc)
        {
            string query = "INSERT INTO SANBAY VALUES (@Ma, @Ten, @TP, @Nuoc)";
            return DataProvider.Instance.ExecuteNonQuery(query, new object[] { ma, ten, tp, nuoc }) > 0;
        }

        public bool SuaSanBay(string ma, string ten, string tp, string nuoc)
        {
            string query = "UPDATE SANBAY SET TENSANBAY = @Ten, THANHPHO = @TP, DATNUOC = @Nuoc WHERE MASANBAY = @Ma";
            return DataProvider.Instance.ExecuteNonQuery(query, new object[] { ten, tp, nuoc, ma }) > 0;
        }

        public bool XoaSanBay(string ma)
        {
            string query = "DELETE SANBAY WHERE MASANBAY = @Ma";
            return DataProvider.Instance.ExecuteNonQuery(query, new object[] { ma }) > 0;
        }
    }
}
