using QuanLyBanVeMayBay.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyBanVeMayBay.DAL
{
    public class TaiKhoanDAL
    {
            private static TaiKhoanDAL instance;
            public static TaiKhoanDAL Instance
            {
                get { if (instance == null) instance = new TaiKhoanDAL(); return instance; }
                private set { instance = value; }
            }

            private TaiKhoanDAL() { }

            public DataTable GetListTaiKhoan()
            {
                string query = "SELECT MaTK, TenDangNhap, MatKhau, VaiTro, NgayTao FROM TaiKhoan";
                return DataProvider.Instance.ExecuteQuery(query);
            }

            public bool ThemTaiKhoan(string maTK, string tenDN, string matKhau, string vaiTro)
            {
                string query = "INSERT INTO TaiKhoan (MaTK, TenDangNhap, MatKhau, VaiTro, NgayTao) VALUES (@maTK, @tenDN, @matKhau, @vaiTro, GETDATE())";

                int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { maTK, tenDN, matKhau, vaiTro });
                return result > 0;
            }

            public bool SuaTaiKhoan(string maTK, string tenDN, string matKhau, string vaiTro)
            {
                string query = "UPDATE TaiKhoan SET TenDangNhap = @tenDN, MatKhau = @matKhau, VaiTro = @vaiTro WHERE MaTK = @maTK";

                int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { tenDN, matKhau, vaiTro, maTK });
                return result > 0;
            }

            public bool XoaTaiKhoan(string maTK)
            {
                string query = "DELETE FROM TaiKhoan WHERE MaTK = @maTK";
                int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { maTK });
                return result > 0;
            }

            public bool CheckExistMaTK(string maTK)
            {
                string query = "SELECT COUNT(*) FROM TaiKhoan WHERE MaTK = @maTK";
                int result = (int)DataProvider.Instance.ExecuteScalar(query, new object[] { maTK });
                return result > 0;
            }

            public bool CheckExistTenDN(string tenDN)
            {
                string query = "SELECT COUNT(*) FROM TaiKhoan WHERE TenDangNhap = @tenDN";
                int result = (int)DataProvider.Instance.ExecuteScalar(query, new object[] { tenDN });
                return result > 0;
            }
    }
}
