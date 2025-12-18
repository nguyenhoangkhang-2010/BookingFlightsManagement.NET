using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace QuanLyBanVeMayBay.DAL
{
    public class ChuyenBayDAL
    {
        private static ChuyenBayDAL instance;
        public static ChuyenBayDAL Instance
        {
            get { if (instance == null) instance = new ChuyenBayDAL(); return instance; }
            private set { instance = value; }
        }
        private ChuyenBayDAL() { }

        public DataTable GetUpcomingFlights()
        {
            string query = @"
                SELECT TOP 50
                    CB.MACHUYENBAY, 
                    HHK.TENHANG, 
                    SB_DI.TENSANBAY AS SanBayDi, 
                    SB_DEN.TENSANBAY AS SanBayDen, 
                    CB.THOIGIANXUATPHAT, 
                    CB.THOIGIANDEN, 
                    CB.SOLUONGGHE,
                    CB.THOIGIANDUNG
                FROM CHUYENBAY CB
                JOIN HANGHANGKHONG HHK ON CB.MAHANG = HHK.MAHANG
                JOIN TUYENBAY TB ON CB.MATUYENBAY = TB.MATUYENBAY
                JOIN SANBAY SB_DI ON TB.MASANBAYDI = SB_DI.MASANBAY
                JOIN SANBAY SB_DEN ON TB.MASANBAYDEN = SB_DEN.MASANBAY
                WHERE CB.THOIGIANXUATPHAT > GETDATE() 
                ORDER BY CB.THOIGIANXUATPHAT ASC";

            return DataProvider.Instance.ExecuteQuery(query);
        }

        public DataTable SearchChuyenBay(string maSanBayDi, string maSanBayDen, DateTime ngayDi)
        {
            string query = @"
                SELECT 
                    CB.MACHUYENBAY, 
                    HHK.TENHANG, 
                    SB_DI.TENSANBAY AS SanBayDi, 
                    SB_DEN.TENSANBAY AS SanBayDen, 
                    CB.THOIGIANXUATPHAT, 
                    CB.THOIGIANDEN, 
                    CB.SOLUONGGHE,
                    CB.THOIGIANDUNG
                FROM CHUYENBAY CB
                JOIN HANGHANGKHONG HHK ON CB.MAHANG = HHK.MAHANG
                JOIN TUYENBAY TB ON CB.MATUYENBAY = TB.MATUYENBAY
                JOIN SANBAY SB_DI ON TB.MASANBAYDI = SB_DI.MASANBAY
                JOIN SANBAY SB_DEN ON TB.MASANBAYDEN = SB_DEN.MASANBAY
                WHERE 
                    SB_DI.MASANBAY = @SanBayDi 
                    AND SB_DEN.MASANBAY = @SanBayDen
                    AND CAST(CB.THOIGIANXUATPHAT AS DATE) = @NgayDi
                    AND CB.THOIGIANXUATPHAT > GETDATE()";
            string strNgayDi = ngayDi.ToString("yyyy-MM-dd");

            return DataProvider.Instance.ExecuteQuery(query, new object[] { maSanBayDi, maSanBayDen, strNgayDi });
        }

        public DataTable GetChuyenBayByMa(string maCB)
        {
            string query = @"SELECT 
            CB.MACHUYENBAY, HHK.TENHANG, 
            SB_DI.TENSANBAY AS SanBayDi, SB_DI.THANHPHO AS TP_Di,
            SB_DEN.TENSANBAY AS SanBayDen, SB_DEN.THANHPHO AS TP_Den,
            CB.THOIGIANXUATPHAT, CB.THOIGIANDEN, CB.THOIGIANDUNG, CB.SOLUONGGHE
                FROM CHUYENBAY CB
                JOIN HANGHANGKHONG HHK ON CB.MAHANG = HHK.MAHANG
                JOIN TUYENBAY TB ON CB.MATUYENBAY = TB.MATUYENBAY
                JOIN SANBAY SB_DI ON TB.MASANBAYDI = SB_DI.MASANBAY
                JOIN SANBAY SB_DEN ON TB.MASANBAYDEN = SB_DEN.MASANBAY
                WHERE CB.MACHUYENBAY = @MaCB";

            return DataProvider.Instance.ExecuteQuery(query, new object[] { maCB });
        }

        public bool ThemChuyenBay(string maCB, string maTuyen, string maHang, int ghe, int phut, DateTime di, DateTime den)
        {
            string query = "INSERT INTO CHUYENBAY VALUES (@MaCB, @MaTuyen, @MaHang, @Ghe, @Phut, @Di, @Den)";
            return DataProvider.Instance.ExecuteNonQuery(query, new object[] { maCB, maTuyen, maHang, ghe, phut, di, den }) > 0;
        }

        public bool SuaChuyenBay(string maCB, string maTuyen, string maHang, int ghe, int phut, DateTime di, DateTime den)
        {
            string query = "UPDATE CHUYENBAY SET MATUYENBAY=@MaTuyen, MAHANG=@MaHang, SOLUONGGHE=@Ghe, " +
                           "THOIGIANDUNG=@Phut, THOIGIANXUATPHAT=@Di, THOIGIANDEN=@Den WHERE MACHUYENBAY=@MaCB";
            return DataProvider.Instance.ExecuteNonQuery(query, new object[] { maTuyen, maHang, ghe, phut, di, den, maCB }) > 0;
        }

        public bool XoaChuyenBay(string maCB)
        {
            string queryXoaGhe = "DELETE FROM GHE WHERE MACHUYENBAY = @MaCB";
            DataProvider.Instance.ExecuteNonQuery(queryXoaGhe, new object[] { maCB });
            string query = "DELETE CHUYENBAY WHERE MACHUYENBAY = @MaCB";
            return DataProvider.Instance.ExecuteNonQuery(query, new object[] { maCB }) > 0;
        }

        public DataTable GetFullListChuyenBay()
        {
            string query = @"SELECT 
            CB.MACHUYENBAY, 
            CB.MATUYENBAY, 
            CB.MAHANG,    
            HHK.TENHANG, 
            SB_DI.TENSANBAY AS SanBayDi, 
            SB_DEN.TENSANBAY AS SanBayDen, 
            CB.THOIGIANXUATPHAT, 
            CB.THOIGIANDEN, 
            CB.SOLUONGGHE,
            CB.THOIGIANDUNG
                FROM CHUYENBAY CB
                JOIN HANGHANGKHONG HHK ON CB.MAHANG = HHK.MAHANG
                JOIN TUYENBAY TB ON CB.MATUYENBAY = TB.MATUYENBAY
                JOIN SANBAY SB_DI ON TB.MASANBAYDI = SB_DI.MASANBAY
                JOIN SANBAY SB_DEN ON TB.MASANBAYDEN = SB_DEN.MASANBAY";

            return DataProvider.Instance.ExecuteQuery(query);
        }

        public void TuDongSinhGhe(string maCB, int tongSoGhe)
        {
            int soGheMotHang = 6;
            char[] tenCot = new char[] { 'A', 'B', 'C', 'D', 'E', 'F' };

            string maThuongGia = "HV03";
            string maPhoThong = "HV01";

            for (int i = 0; i < tongSoGhe; i++)
            {
                int soHang = (i / soGheMotHang) + 1;
                int chiSoCot = i % soGheMotHang;
                string tenGhe = soHang.ToString() + tenCot[chiSoCot];

                string hangVe = (i < 12) ? maThuongGia : maPhoThong;


                string query = "INSERT INTO GHE(MAGHE, MACHUYENBAY, MAHANGVE, TRANGTHAI) VALUES (@Ghe, @MaCB, @Hang, N'Trống')";

                DataProvider.Instance.ExecuteNonQuery(query, new object[] { tenGhe, maCB, hangVe });
            }
        }
    }
}