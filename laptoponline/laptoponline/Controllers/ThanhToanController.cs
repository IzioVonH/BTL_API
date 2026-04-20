using Microsoft.AspNetCore.Mvc;
using laptoponline.Models;

namespace laptoponline.Controllers
{
    [Route("api/thanhtoan")]
    [ApiController]
    public class ThanhToanController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ThanhToanController(AppDbContext context)
        {
            _context = context;
        }

        // GET
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.ThanhToans.ToList());
        }

        // POST: thanh toán đơn hàng
        [HttpPost]
        public IActionResult Create(ThanhToan tt)
        {
            tt.NgayThanhToan = DateTime.Now;
            tt.TrangThai = "DA_THANH_TOAN";

            _context.ThanhToans.Add(tt);

          
            var hd = new HoaDon
            {
                MaDon = tt.MaDon,
                TongTien = tt.SoTien,
                TrangThai = "DA_THANH_TOAN",
                NgayTao = DateTime.Now
            };

            _context.HoaDons.Add(hd);

            _context.SaveChanges();

            return Ok(new { thanhToan = tt, hoaDon = hd });
        }
    }
}