using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace laptoponline.Models
{
    [Table("NhanVien")]
    public class NhanVien
    {
        [Key]
        public int MaNV { get; set; }

        public string TenNV { get; set; }
        public string SoDienThoai { get; set; }
        public string DiaChi { get; set; }

        public int MaTaiKhoan { get; set; }
    }
}