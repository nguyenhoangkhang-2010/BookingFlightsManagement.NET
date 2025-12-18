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
    public class AccountDAL
    {
        private static AccountDAL instance;
        public static AccountDAL Instance
        {
            get { if (instance == null) instance = new AccountDAL(); return instance; }
            private set { instance = value; }
        }

        private AccountDAL() { }
        private string connectionSTR = @"Data Source=HOANGKHANG\MSSQLSERVER03;Initial Catalog=HETHONGBANVEMAYBAY1;Integrated Security=True;";
        public bool Login(string userName, string passWord)
        {
            string query = "SELECT * FROM TaiKhoan WHERE TenDangNhap = @user AND MatKhau = @pass";
            object[] param = new object[] { userName, passWord };

            DataTable result = DataProvider.Instance.ExecuteQuery(query, param);
            return result.Rows.Count > 0;
        }

        public Account GetAccountByUserName(string userName)
        {
            string query = "SELECT * FROM TaiKhoan WHERE TenDangNhap = @user";
            object[] param = new object[] { userName };
            DataTable data = DataProvider.Instance.ExecuteQuery(query, param);

            foreach (DataRow item in data.Rows)
            {
                return new Account(item);
            }
            return null;
        }
        public string GetDisplayName(string maTK)
        {
            string tenHienThi = "";

            string queryQL = "SELECT TENQUANLY FROM QUANLY WHERE MaTk = '" + maTK + "'";
            DataTable dtQL = DataProvider.Instance.ExecuteQuery(queryQL);
            if (dtQL.Rows.Count > 0)
            {
                return dtQL.Rows[0]["TENQUANLY"].ToString();
            }

            string queryKH = "SELECT HOTEN FROM KHACHHANG WHERE MaTk = '" + maTK + "'";
            DataTable dtKH = DataProvider.Instance.ExecuteQuery(queryKH);
            if (dtKH.Rows.Count > 0)
            {
                return dtKH.Rows[0]["HOTEN"].ToString();
            }

            return "Người dùng ẩn danh";
        }
    }
}
