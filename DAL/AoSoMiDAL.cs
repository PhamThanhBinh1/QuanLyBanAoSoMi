using System.Data;
using System.Data.SqlClient;
using ShopAoSoMi.DTO;

namespace ShopAoSoMi.DAL
{
    public class AoSoMiDAL
    {
        public DataTable GetAll()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = DbConnect.GetConnection())
            {
                conn.Open();
                new SqlDataAdapter("SELECT * FROM SanPham", conn).Fill(dt);
            }
            return dt;
        }
        public bool Insert(AoSoMi s)
        {
            using (SqlConnection conn = DbConnect.GetConnection())
            {
                conn.Open();
                string q = "INSERT INTO SanPham VALUES (@Ten, @Hieu, @Sz, @Gia, @Sl)";
                SqlCommand cmd = new SqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@Ten", s.TenSP);
                cmd.Parameters.AddWithValue("@Hieu", s.ThuongHieu);
                cmd.Parameters.AddWithValue("@Sz", s.Size);
                cmd.Parameters.AddWithValue("@Gia", s.GiaBan);
                cmd.Parameters.AddWithValue("@Sl", s.SoLuong);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
        public bool Update(AoSoMi s)
        {
            using (SqlConnection conn = DbConnect.GetConnection())
            {
                conn.Open();
                string q = "UPDATE SanPham SET TenSP=@Ten, ThuongHieu=@Hieu, Size=@Sz, GiaBan=@Gia, SoLuong=@Sl WHERE MaSP=@Ma";
                SqlCommand cmd = new SqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@Ma", s.MaSP);
                cmd.Parameters.AddWithValue("@Ten", s.TenSP);
                cmd.Parameters.AddWithValue("@Hieu", s.ThuongHieu);
                cmd.Parameters.AddWithValue("@Sz", s.Size);
                cmd.Parameters.AddWithValue("@Gia", s.GiaBan);
                cmd.Parameters.AddWithValue("@Sl", s.SoLuong);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
        public bool Delete(int ma)
        {
            using (SqlConnection conn = DbConnect.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM SanPham WHERE MaSP=@Ma", conn);
                cmd.Parameters.AddWithValue("@Ma", ma);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
        public DataTable Search(string key)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = DbConnect.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM SanPham WHERE TenSP LIKE @k OR ThuongHieu LIKE @k", conn);
                cmd.Parameters.AddWithValue("@k", "%" + key + "%");
                new SqlDataAdapter(cmd).Fill(dt);
            }
            return dt;
        }
    }
}