using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyBanVeMayBay.DAL
{
    public class DoanhThuDAL
    {
            private static DoanhThuDAL instance;
            public static DoanhThuDAL Instance
            {
                get { if (instance == null) instance = new DoanhThuDAL(); return instance; }
                private set { instance = value; }
            }

            private DoanhThuDAL() { }

            private string connectionSTR = @"Data Source=HOANGKHANG\MSSQLSERVER03;Initial Catalog=HETHONGBANVEMAYBAY1;Integrated Security=True;";

            public DataTable GetRevenueByTicket(DateTime startDate, DateTime endDate)
            {
                DataTable dt = new DataTable();

                using (SqlConnection conn = new SqlConnection(connectionSTR))
                {
                    conn.Open();
                    string sql = @"
                    SELECT h.TENHANGVE, SUM(v.GIATIEN) AS DoanhThu
                    FROM VE v
                    JOIN HANGVE h ON v.MAHANGVE = h.MAHANGVE
                    JOIN DATVE d ON v.MADATVE = d.MADATVE
                    JOIN THANHTOAN t ON t.MAVE = v.MAVE
                    WHERE t.NGAYGD >= @StartDate AND t.NGAYGD < @EndDate
                    GROUP BY h.TENHANGVE
                    ORDER BY DoanhThu DESC
                ";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = startDate;
                        cmd.Parameters.Add("@EndDate", SqlDbType.DateTime).Value = endDate;

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }

                return dt;
            }

            public DataTable GetRevenueByAirline(DateTime startDate, DateTime endDate)
            {
                DataTable dt = new DataTable();

                using (SqlConnection conn = new SqlConnection(connectionSTR))
                {
                    conn.Open();
                    string sql = @"
                    SELECT hh.TENHANG, SUM(v.GIATIEN) AS DoanhThu
                    FROM VE v
                    JOIN DATVE d ON v.MADATVE = d.MADATVE
                    JOIN CHUYENBAY cb ON d.MACHUYENBAY = cb.MACHUYENBAY
                    JOIN HANGHANGKHONG hh ON cb.MAHANG = hh.MAHANG
                    JOIN THANHTOAN t ON t.MAVE = v.MAVE
                    WHERE t.NGAYGD >= @StartDate AND t.NGAYGD < @EndDate
                    GROUP BY hh.TENHANG
                    ORDER BY DoanhThu DESC
                ";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@StartDate", SqlDbType.DateTime).Value = startDate;
                        cmd.Parameters.Add("@EndDate", SqlDbType.DateTime).Value = endDate;

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }

                return dt;
            }
        }
    }