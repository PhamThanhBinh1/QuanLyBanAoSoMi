namespace ShopAoSoMi.DTO
{
    public class AoSoMi
    {
        public int MaSP { get; set; }
        public string TenSP { get; set; }
        public string ThuongHieu { get; set; }
        public string Size { get; set; }
        public decimal GiaBan { get; set; }
        public int SoLuong { get; set; }
        public AoSoMi() { }
        public AoSoMi(int ma, string ten, string hieu, string sz, decimal gia, int sl)
        {
            MaSP = ma; TenSP = ten; ThuongHieu = hieu; Size = sz; GiaBan = gia; SoLuong = sl;
        }
    }
}