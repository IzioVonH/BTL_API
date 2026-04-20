using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace laptoponline.Models
{
    [Table("ChiTietGioHang")]
    public class ChiTietGioHang
    {
        [Key]
        public int MaGioHang { get; set; }

        [Key]
        public int MaSP { get; set; }

        public int SoLuong { get; set; }
    }
}