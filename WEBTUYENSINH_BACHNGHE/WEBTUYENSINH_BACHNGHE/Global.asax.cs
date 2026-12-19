using System;
using System.Configuration;
using System.Data;
using System.Data.Entity.Core.EntityClient;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace WEBTUYENSINH_BACHNGHE
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            //Khởi tạo bộ đếm người dùng đang online và nạp số liệu từ SQL Server
            Application["DangOnline"] = 0;
            CapNhatThongKeTruyCap(tangLuot: false);
        }

        protected void Session_Start(object sender, EventArgs e)
        { 
            Application.Lock();
            try
            { 
                int dangOnline = Application["DangOnline"] != null ? Convert.ToInt32(Application["DangOnline"]) : 0;
                Application["DangOnline"] = dangOnline + 1;

                //Ghi nhận +1 lượt truy cập mới vào SQL Server và làm mới biến Application
                CapNhatThongKeTruyCap(tangLuot: true);
            }
            finally
            {
                Application.UnLock();
            }
        }

        protected void Session_End(object sender, EventArgs e)
        {
            Application.Lock();
            try
            {
                int dangOnline = Application["DangOnline"] != null ? Convert.ToInt32(Application["DangOnline"]) : 0;
                Application["DangOnline"] = dangOnline > 0 ? dangOnline - 1 : 0;
            }
            finally
            {
                Application.UnLock();
            }
        }
        private string GetSqlConnectionString()
        {
            // Lấy chuỗi kết nối Entity Framework hiện có trong Web.config và tách lấy Provider Connection String
            var efConn = ConfigurationManager.ConnectionStrings["WEBTUYENSINH_BACHNGHEEntities"];
            if (efConn != null && !string.IsNullOrWhiteSpace(efConn.ConnectionString))
            {
                if (efConn.ConnectionString.IndexOf("metadata=", StringComparison.OrdinalIgnoreCase) >= 0)
                { 
                    var builder = new EntityConnectionStringBuilder(efConn.ConnectionString);
                    return builder.ProviderConnectionString;
                }
                return efConn.ConnectionString;
            }

            //Dự phòng nếu dùng chuỗi kết nối ADO.NET thuần
            var defaultConn = ConfigurationManager.ConnectionStrings["DefaultConnection"];
            return defaultConn != null ? defaultConn.ConnectionString : string.Empty;
        }

        private void CapNhatThongKeTruyCap(bool tangLuot)
        {
            try
            {
                string connStr = GetSqlConnectionString();
                if (string.IsNullOrWhiteSpace(connStr)) return;

                using (var conn = new SqlConnection(connStr))
                using (var cmd = new SqlCommand("dbo.sp_CapNhatVaLayThongKeTruyCap", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@TangLuot", SqlDbType.Bit).Value = tangLuot ? 1 : 0;

                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Application["HomNay"] = reader["HomNay"] != DBNull.Value ? Convert.ToInt64(reader["HomNay"]) : 0L;
                            Application["HomQua"] = reader["HomQua"] != DBNull.Value ? Convert.ToInt64(reader["HomQua"]) : 0L;
                            Application["TongCong"] = reader["TongCong"] != DBNull.Value ? Convert.ToInt64(reader["TongCong"]) : 0L;
                        }
                    }
                   
                }
            }
            catch
            {
                //Giữ giá trị mặc định an toàn nếu SQL Server không phản hồi hoặc lỗi, không làm gián đoạn ứng dụng
                if (Application["HomNay"] == null) Application["HomNay"] = 0L;
                if (Application["HomQua"] == null) Application["HomQua"] = 0L;
                if (Application["TongCong"] == null) Application["TongCong"] = 0L;
            }
        }
    }
}
