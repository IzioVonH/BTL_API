using Microsoft.AspNetCore.Mvc;
using laptoponline.Models;

namespace laptoponline.Controllers
{
    [Route("api/khachhang")]
    [ApiController]
    public class KhachHangController : ControllerBase
    {
        private readonly AppDbContext _context;

        public KhachHangController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/khachhang
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.KhachHangs.ToList());
        }

        // GET: api/khachhang/1
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var kh = _context.KhachHangs.Find(id);
            if (kh == null) return NotFound();
            return Ok(kh);
        }

        // POST: api/khachhang
        [HttpPost]
        public IActionResult Create(KhachHang kh)
        {
            _context.KhachHangs.Add(kh);
            _context.SaveChanges();
            return Ok(kh);
        }

        // PUT: api/khachhang/1
        [HttpPut("{id}")]
        public IActionResult Update(int id, KhachHang kh)
        {
            var data = _context.KhachHangs.Find(id);
            if (data == null) return NotFound();

            data.TenKH = kh.TenKH;
            data.Email = kh.Email;
            data.SoDienThoai = kh.SoDienThoai;
            data.DiaChi = kh.DiaChi;

            _context.SaveChanges();
            return Ok(data);
        }

        // DELETE: api/khachhang/1
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var kh = _context.KhachHangs.Find(id);
            if (kh == null) return NotFound();

            _context.KhachHangs.Remove(kh);
            _context.SaveChanges();
            return Ok();
        }
    }
}