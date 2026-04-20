namespace laptoponline.Models
{
    public class SanPhamAnh
    {
        public int MaAnh { get; set; }
        public int MaSP { get; set; }
        public string DuongDanAnh { get; set; }
        public bool LaAnhChinh { get; set; }

        public SanPham SanPham { get; set; }
    }
}
