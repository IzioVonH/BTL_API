using Microsoft.AspNetCore.Mvc;
using laptoponline.Models;

namespace laptoponline.Controllers
{
    [Route("api/giohang")]
    [ApiController]
    public class GioHangController : ControllerBase
    {
        private readonly AppDbContext _context;

        public GioHangController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/giohang
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.GioHangs.ToList());
        }

        // GET: api/giohang/khachhang/1
        [HttpGet("khachhang/{idKH}")]
        public IActionResult GetByKhachHang(int idKH)
        {
            var cart = _context.GioHangs.FirstOrDefault(x => x.MaKH == idKH);
            return Ok(cart);
        }

        // POST: tạo giỏ hàng
        [HttpPost]
        public IActionResult Create(GioHang gh)
        {
            _context.GioHangs.Add(gh);
            _context.SaveChanges();
            return Ok(gh);
        }
    }
}