using System.Data.SqlClient;
namespace ShopAoSoMi.DAL
{
    public class TaiKhoanDAL
    {
        public bool CheckLogin(string u, string p)
        {
            using (SqlConnection conn = DbConnect.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM TaiKhoan WHERE TenDangNhap=@u AND MatKhau=@p", conn);
                cmd.Parameters.AddWithValue("@u", u);
                cmd.Parameters.AddWithValue("@p", p);
                return (int)cmd.ExecuteScalar() > 0;
            }
        }
    }
}