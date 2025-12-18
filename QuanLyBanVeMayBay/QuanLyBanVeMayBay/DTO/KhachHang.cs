using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyBanVeMayBay.DTO
{
    public class KhachHang
    {
        public string MaKH { get; set; }
        public string TenKH { get; set; }
        public string SDT { get; set; }
        public string CCCD { get; set; }
        public string DiaChi { get; set; }
        public DateTime NgaySinh { get; set; }
        public string GioiTinh { get; set; }
        public string MaTK { get; set; }

        public KhachHang() { }

        public KhachHang(DataRow row)
        {
            this.MaKH = row["MAKH"].ToString();
            this.TenKH = row["HOTEN"].ToString();
            this.SDT = row["SDT"].ToString();
            this.CCCD = row["CCCD"].ToString();
            this.DiaChi = row["DIACHI"].ToString();

            if (row["NGAYSINH"] != DBNull.Value)
                this.NgaySinh = (DateTime)row["NGAYSINH"];

            this.GioiTinh = row["GIOITINH"].ToString();
            this.MaTK = row["MaTk"].ToString();
        }
    }
}
