using Microsoft.AspNetCore.Mvc;
using laptoponline.Models;

namespace laptoponline.Controllers
{
    [Route("api/hoadon")]
    [ApiController]
    public class HoaDonController : ControllerBase
    {
        private readonly AppDbContext _context;

        public HoaDonController(AppDbContext context)
        {
            _context = context;
        }

        // GET tất cả
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.HoaDons.ToList());
        }

        // GET theo đơn
        [HttpGet("{maDon}")]
        public IActionResult GetByDon(int maDon)
        {
            var hd = _context.HoaDons.FirstOrDefault(x => x.MaDon == maDon);
            if (hd == null) return NotFound();
            return Ok(hd);
        }
    }
}