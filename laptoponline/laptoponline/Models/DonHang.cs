using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace laptoponline.Models
{
    [Table("DonHang")]
    public class DonHang
    {
        [Key]
        public int MaDon { get; set; }

        public int MaKH { get; set; }

        public DateTime NgayDat { get; set; } = DateTime.Now;

        public string TrangThai { get; set; } = "CHO_XAC_NHAN";
    }
}