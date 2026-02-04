namespace ShopAoSoMi.BLL
{
    public class TaiKhoanBLL
    {
        public bool Login(string u, string p) => new DAL.TaiKhoanDAL().CheckLogin(u, p);
    }
}