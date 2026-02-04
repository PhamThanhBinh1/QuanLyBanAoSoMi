using System.Data.SqlClient; // Đảm bảo đã cài NuGet ở Bước 2

namespace ShopAoSoMi.DAL
{
    public class DbConnect
    {
        public static SqlConnection GetConnection()
        {
            // Sửa tên máy chủ ở Data Source=. nếu cần
            // LƯU Ý: Phải có ";TrustServerCertificate=True" ở cuối dòng này trong .NET 8.0
            string strCon = @"Data Source=.\SQLEXPRESS;Initial Catalog=ShopAoSoMi;Integrated Security=True;TrustServerCertificate=True";

            return new SqlConnection(strCon);
        }
    }
}