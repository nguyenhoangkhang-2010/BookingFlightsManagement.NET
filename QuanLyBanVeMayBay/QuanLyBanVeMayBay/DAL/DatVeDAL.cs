using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyBanVeMayBay.DAL
{
    public class DatVeDAL
    {
        private static DatVeDAL instance;
        public static DatVeDAL Instance
        {
            get { if (instance == null) instance = new DatVeDAL(); return instance; }
            private set { instance = value; }
        }
        private DatVeDAL() { }

        private string connectionSTR = @"Data Source=HOANGKHANG\MSSQLSERVER03;Initial Catalog=HETHONGBANVEMAYBAY1;Integrated Security=True;";

        public DataTable GetHangVe()
        {
            return DataProvider.Instance.ExecuteQuery("SELECT * FROM HANGVE");
        }

        public DataTable GetLoaiVe()
        {
            return DataProvider.Instance.ExecuteQuery("SELECT * FROM LOAIVE");
        }

        public bool DatVeGiaoDich(string maDatVe, string maKH, string maCB, string maVe,
                                  string maHangVe, string maLoaiVe, decimal giaTien,
                                  string maTT, string maGhe)
        {
            using (SqlConnection conn = new SqlConnection(connectionSTR))
            {
                conn.Open();

                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // A. INSERT BẢNG DATVE
                    string query1 = "INSERT INTO DATVE(MADATVE, MAKH, MACHUYENBAY, NGAYDAT, TRANGTHAI) " +
                                    "VALUES (@MaDV, @MaKH, @MaCB, GETDATE(), N'Đã thanh toán')";
                    SqlCommand cmd1 = new SqlCommand(query1, conn, transaction);
                    cmd1.Parameters.AddWithValue("@MaDV", maDatVe);
                    cmd1.Parameters.AddWithValue("@MaKH", maKH);
                    cmd1.Parameters.AddWithValue("@MaCB", maCB);
                    cmd1.ExecuteNonQuery();

                    // B. INSERT BẢNG VE
                    string query2 = "INSERT INTO VE(MAVE, MADATVE, GIATIEN, MAHANGVE, MALOAIVE, MAGHE) " +
                                    "VALUES (@MaVe, @MaDV, @Gia, @MaHV, @MaLV, @Ghe)";
                    SqlCommand cmd2 = new SqlCommand(query2, conn, transaction);
                    cmd2.Parameters.AddWithValue("@MaVe", maVe);
                    cmd2.Parameters.AddWithValue("@MaDV", maDatVe);
                    cmd2.Parameters.AddWithValue("@Gia", giaTien);
                    cmd2.Parameters.AddWithValue("@MaHV", maHangVe);
                    cmd2.Parameters.AddWithValue("@MaLV", maLoaiVe);
                    cmd2.Parameters.AddWithValue("@Ghe", maGhe);
                    cmd2.ExecuteNonQuery();

                    // C. INSERT BẢNG THANHTOAN
                    string query3 = "INSERT INTO THANHTOAN(MATT, MAVE, NGAYGD, PHUONGTHUCTT, TONGTIEN) " +
                                    "VALUES (@MaTT, @MaVe, GETDATE(), N'Trực tuyến', @TongTien)";
                    SqlCommand cmd3 = new SqlCommand(query3, conn, transaction);
                    cmd3.Parameters.AddWithValue("@MaTT", maTT);
                    cmd3.Parameters.AddWithValue("@MaVe", maVe);
                    cmd3.Parameters.AddWithValue("@TongTien", giaTien);
                    cmd3.ExecuteNonQuery();

                    // D. UPDATE BẢNG CHUYENBAY 
                    string query4 = "UPDATE CHUYENBAY SET SOLUONGGHE = SOLUONGGHE - 1 WHERE MACHUYENBAY = @MaCB";
                    SqlCommand cmd4 = new SqlCommand(query4, conn, transaction);
                    cmd4.Parameters.AddWithValue("@MaCB", maCB);
                    cmd4.ExecuteNonQuery();

                    // E. UPDATE BẢNG GHE 
                    string query5 = "UPDATE GHE SET TRANGTHAI = N'Đã đặt' WHERE MACHUYENBAY = @MaCB AND MAGHE = @Ghe";
                    SqlCommand cmd5 = new SqlCommand(query5, conn, transaction);
                    cmd5.Parameters.AddWithValue("@MaCB", maCB);
                    cmd5.Parameters.AddWithValue("@Ghe", maGhe);
                    cmd5.ExecuteNonQuery();

                    transaction.Commit();
                    return true;
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    return false;
                }
            }
        }
    }
}
