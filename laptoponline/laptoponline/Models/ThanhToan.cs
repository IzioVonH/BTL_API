using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace laptoponline.Models
{
    [Table("ThanhToan")]
    public class ThanhToan
    {
        [Key]
        public int MaThanhToan { get; set; }

        public int MaDon { get; set; }

        public string PhuongThuc { get; set; } // COD, MOMO, VNPAY
        public string TrangThai { get; set; }  // DA_THANH_TOAN / CHO_THANH_TOAN

        public decimal SoTien { get; set; }

        public DateTime? NgayThanhToan { get; set; }
    }
}