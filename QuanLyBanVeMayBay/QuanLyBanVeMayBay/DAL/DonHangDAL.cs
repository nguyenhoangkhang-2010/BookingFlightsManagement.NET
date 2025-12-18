using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyBanVeMayBay.DAL
{
    public class DonHangDAL
    {
        private static DonHangDAL instance;
        public static DonHangDAL Instance
        {
            get { if (instance == null) instance = new DonHangDAL(); return instance; }
            private set { instance = value; }
        }
        private DonHangDAL() { }

        public DataTable GetDanhSachDonHang()
        {
            string query = @"
                SELECT 
                    D.MADATVE, 
                    D.MAKH, KH.HOTEN, KH.SDT, -- Thông tin khách
                    D.MACHUYENBAY, 
                    D.NGAYDAT, 
                    D.TRANGTHAI,
                    T.TONGTIEN, 
                    T.PHUONGTHUCTT
                FROM DATVE D
                JOIN KHACHHANG KH ON D.MAKH = KH.MAKH
                LEFT JOIN VE V ON D.MADATVE = V.MADATVE -- Join để lấy Vé liên quan
                LEFT JOIN THANHTOAN T ON V.MAVE = T.MAVE  -- Join để lấy tiền
                ORDER BY D.NGAYDAT DESC";

            return DataProvider.Instance.ExecuteQuery(query);
        }

        public DataTable TimKiemDonHang(string keyword)
        {
            string query = @"
                SELECT 
                    D.MADATVE, D.MAKH, KH.HOTEN, KH.SDT, D.MACHUYENBAY, D.NGAYDAT, D.TRANGTHAI, T.TONGTIEN, T.PHUONGTHUCTT
                FROM DATVE D
                JOIN KHACHHANG KH ON D.MAKH = KH.MAKH
                LEFT JOIN VE V ON D.MADATVE = V.MADATVE 
                LEFT JOIN THANHTOAN T ON V.MAVE = T.MAVE
                WHERE 
                    D.MADATVE LIKE @Keyword OR 
                    KH.HOTEN LIKE @Keyword OR 
                    KH.SDT LIKE @Keyword";

            return DataProvider.Instance.ExecuteQuery(query, new object[] { "%" + keyword + "%" });
        }

        public bool HuyDonHang(string maDatVe, string maCB)
        {
            string connectionSTR = @"Data Source=HOANGKHANG\MSSQLSERVER03;Initial Catalog=HETHONGBANVEMAYBAY1;Integrated Security=True;";

            using (SqlConnection conn = new SqlConnection(connectionSTR))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();
                try
                {
                    string query1 = "UPDATE DATVE SET TRANGTHAI = N'Đã hủy' WHERE MADATVE = @MaDV";
                    SqlCommand cmd1 = new SqlCommand(query1, conn, transaction);
                    cmd1.Parameters.AddWithValue("@MaDV", maDatVe);
                    cmd1.ExecuteNonQuery();

                    string query2 = @"UPDATE GHE SET TRANGTHAI = N'Trống' 
                                      WHERE MACHUYENBAY = @MaCB 
                                      AND MAGHE IN (SELECT MAGHE FROM VE WHERE MADATVE = @MaDV)";
                    SqlCommand cmd2 = new SqlCommand(query2, conn, transaction);
                    cmd2.Parameters.AddWithValue("@MaCB", maCB);
                    cmd2.Parameters.AddWithValue("@MaDV", maDatVe);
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
