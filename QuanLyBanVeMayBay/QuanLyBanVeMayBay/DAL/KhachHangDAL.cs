using QuanLyBanVeMayBay.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyBanVeMayBay.DAL
{
    public class KhachHangDAL
    {
        private static KhachHangDAL instance;
        public static KhachHangDAL Instance
        {
            get { if (instance == null) instance = new KhachHangDAL(); return instance; }
            private set { instance = value; }
        }
        private KhachHangDAL() { }
        private string connectionSTR = @"Data Source=HOANGKHANG\MSSQLSERVER03;Initial Catalog=HETHONGBANVEMAYBAY1;Integrated Security=True;";

        public KhachHang GetKhachHangByMaTK(string maTK)
        {
            string query = "SELECT * FROM KHACHHANG WHERE MaTk = '" + maTK + "'";
            DataTable data = DataProvider.Instance.ExecuteQuery(query);

            if (data.Rows.Count > 0)
            {
                return new KhachHang(data.Rows[0]);
            }
            return null; 
        }

        public bool LuuThongTin(string maTK, string hoTen, string sdt, string cccd, string diaChi, DateTime ngaySinh, string gioiTinh)
        {
            KhachHang kh = GetKhachHangByMaTK(maTK);

            if (kh == null)
            {
                string maKHMoi = "KH" + DateTime.Now.ToString("ddHHss");

                string query = "INSERT INTO KHACHHANG(MAKH, HOTEN, SDT, CCCD, DIACHI, NGAYSINH, GIOITINH, MaTk) " +
                               "VALUES (@MaKH, @Ten, @SDT, @CCCD, @DiaChi, @NgaySinh, @GT, @MaTK)";

                int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { maKHMoi, hoTen, sdt, cccd, diaChi, ngaySinh, gioiTinh, maTK });
                return result > 0;
            }
            else
            {
                string query = "UPDATE KHACHHANG SET HOTEN=@Ten, SDT=@SDT, CCCD=@CCCD, DIACHI=@DiaChi, NGAYSINH=@NgaySinh, GIOITINH=@GT " +
                               "WHERE MaTk = @MaTK";

                int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { hoTen, sdt, cccd, diaChi, ngaySinh, gioiTinh, maTK });
                return result > 0;
            }
        }
        public DataTable GetDanhSachKhachHang()
        {
            string query = @"
        SELECT 
            KH.MAKH, 
            KH.HOTEN, 
            KH.SDT, 
            KH.CCCD, 
            KH.GIOITINH, 
            KH.NGAYSINH, 
            KH.DIACHI,
            TK.TenDangNhap 
        FROM KHACHHANG KH
        LEFT JOIN TaiKhoan TK ON KH.MaTk = TK.MaTK";

            return DataProvider.Instance.ExecuteQuery(query);
        }

        public DataTable TimKiemKhachHang(string keyword)
        {
            string query = @"
        SELECT 
            KH.MAKH, KH.HOTEN, KH.SDT, KH.CCCD, KH.GIOITINH, KH.NGAYSINH, KH.DIACHI, TK.TenDangNhap
        FROM KHACHHANG KH
        LEFT JOIN TaiKhoan TK ON KH.MaTk = TK.MaTK
        WHERE 
            KH.HOTEN LIKE @Key OR 
            KH.SDT LIKE @Key OR 
            KH.CCCD LIKE @Key OR 
            KH.MAKH LIKE @Key OR
            TK.TenDangNhap LIKE @Key";

            return DataProvider.Instance.ExecuteQuery(query, new object[] { "%" + keyword + "%" });
        }
    }
}
