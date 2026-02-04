using System.Data;
using ShopAoSoMi.DAL;
using ShopAoSoMi.DTO;

namespace ShopAoSoMi.BLL
{
    public class AoSoMiBLL
    {
        AoSoMiDAL dal = new AoSoMiDAL();
        public DataTable LayDS() => dal.GetAll();
        public DataTable TimKiem(string k) => dal.Search(k);
        public string Them(AoSoMi s) => dal.Insert(s) ? "Thêm thành công!" : "Lỗi thêm";
        public string Sua(AoSoMi s) => dal.Update(s) ? "Sửa thành công!" : "Lỗi sửa";
        public string Xoa(int m) => dal.Delete(m) ? "Xóa thành công!" : "Lỗi xóa";
    }
}