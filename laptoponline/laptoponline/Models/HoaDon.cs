using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace laptoponline.Models
{
    [Table("HoaDon")]
    public class HoaDon
    {
        [Key]
        public int MaHoaDon { get; set; }

        public int MaDon { get; set; }

        public decimal TongTien { get; set; }

        public string TrangThai { get; set; } 

        public DateTime NgayTao { get; set; } = DateTime.Now;
    }
}