using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyBanVeMayBay.DAL
{
    public class LichSuDAL
    {
        private static LichSuDAL instance;
        public static LichSuDAL Instance
        {
            get { if (instance == null) instance = new LichSuDAL(); return instance; }
            private set { instance = value; }
        }
        private LichSuDAL() { }
        public DataTable GetLichSuDatVe(string maTK)
        {
            string query = @"
                SELECT 
                    V.MAVE, 
                    CB.MACHUYENBAY,
                    HHK.TENHANG AS HangBay,
                    SB_DI.TENSANBAY AS NoiDi,
                    SB_DEN.TENSANBAY AS NoiDen,
                    CB.THOIGIANXUATPHAT,
                    V.MAGHE,
                    V.GIATIEN,
                    D.NGAYDAT,
                    D.TRANGTHAI -- 'Đã thanh toán' hoặc 'Đã hủy'
                FROM VE V
                JOIN DATVE D ON V.MADATVE = D.MADATVE
                JOIN KHACHHANG KH ON D.MAKH = KH.MAKH
                JOIN CHUYENBAY CB ON D.MACHUYENBAY = CB.MACHUYENBAY
                JOIN HANGHANGKHONG HHK ON CB.MAHANG = HHK.MAHANG
                JOIN TUYENBAY TB ON CB.MATUYENBAY = TB.MATUYENBAY
                JOIN SANBAY SB_DI ON TB.MASANBAYDI = SB_DI.MASANBAY
                JOIN SANBAY SB_DEN ON TB.MASANBAYDEN = SB_DEN.MASANBAY
                WHERE KH.MaTk = @MaTK
                ORDER BY D.NGAYDAT DESC"; 

            return DataProvider.Instance.ExecuteQuery(query, new object[] { maTK });
        }

        public bool HuyVe(string maVe, string maCB, string maGhe)
        {
            string connectionSTR = @"Data Source=HOANGKHANG\MSSQLSERVER03;Initial Catalog=HETHONGBANVEMAYBAY1;Integrated Security=True;";

            using (SqlConnection conn = new SqlConnection(connectionSTR))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();
                try
                {
                    
                    string query1 = "UPDATE DATVE SET TRANGTHAI = N'Đã hủy' " +
                                    "WHERE MADATVE = (SELECT MADATVE FROM VE WHERE MAVE = @MaVe)";
                    SqlCommand cmd1 = new SqlCommand(query1, conn, transaction);
                    cmd1.Parameters.AddWithValue("@MaVe", maVe);
                    cmd1.ExecuteNonQuery();

                    string query2 = "UPDATE GHE SET TRANGTHAI = N'Trống' WHERE MACHUYENBAY = @MaCB AND MAGHE = @Ghe";
                    SqlCommand cmd2 = new SqlCommand(query2, conn, transaction);
                    cmd2.Parameters.AddWithValue("@MaCB", maCB);
                    cmd2.Parameters.AddWithValue("@Ghe", maGhe);
                    cmd2.ExecuteNonQuery();

                    string query3 = "UPDATE CHUYENBAY SET SOLUONGGHE = SOLUONGGHE + 1 WHERE MACHUYENBAY = @MaCB";
                    SqlCommand cmd3 = new SqlCommand(query3, conn, transaction);
                    cmd3.Parameters.AddWithValue("@MaCB", maCB);
                    cmd3.ExecuteNonQuery();

                    transaction.Commit();
                    return true;
                }
                catch
                {
                    transaction.Rollback();
                    return false;
                }
            }
        }
    }
}
