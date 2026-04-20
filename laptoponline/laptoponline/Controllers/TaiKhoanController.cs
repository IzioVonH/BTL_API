using Microsoft.AspNetCore.Mvc;
using laptoponline.Models;

namespace laptoponline.Controllers
{
    [Route("api/taikhoan")]
    [ApiController]
    public class TaiKhoanController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TaiKhoanController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/taikhoan
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.TaiKhoans.ToList());
        }

        // GET: api/taikhoan/1
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var tk = _context.TaiKhoans.Find(id);
            if (tk == null) return NotFound();
            return Ok(tk);
        }

        // POST: api/taikhoan
        [HttpPost]
        public IActionResult Create(TaiKhoan tk)
        {
            _context.TaiKhoans.Add(tk);
            _context.SaveChanges();
            return Ok(tk);
        }

        // PUT: api/taikhoan/1
        [HttpPut("{id}")]
        public IActionResult Update(int id, TaiKhoan tk)
        {
            var data = _context.TaiKhoans.Find(id);
            if (data == null) return NotFound();

            data.Username = tk.Username;
            data.Password = tk.Password;
            data.MaRole = tk.MaRole;

            _context.SaveChanges();
            return Ok(data);
        }

        // DELETE: api/taikhoan/1
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var tk = _context.TaiKhoans.Find(id);
            if (tk == null) return NotFound();

            _context.TaiKhoans.Remove(tk);
            _context.SaveChanges();
            return Ok();
        }
    }
}