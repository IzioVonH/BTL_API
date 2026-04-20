using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace laptoponline.Models
{
    [Table("SanPham")]
    public class SanPham
    {
        [Key]
        public int MaSP { get; set; }

        public string TenSP { get; set; }
        public string CPU { get; set; }
        public string RAM { get; set; }
        public string GPU { get; set; }
        public decimal GiaBan { get; set; }
        public int SoLuongTon { get; set; }

        public List<SanPhamAnh> AnhSanPhams { get; set; }
    }
}