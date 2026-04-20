using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace laptoponline.Models
{
    [Table("ChiTietDonHang")]
    public class ChiTietDonHang
    {
        [Key]
        public int MaDon { get; set; }

        [Key]
        public int MaSP { get; set; }

        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
    }
}