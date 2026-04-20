using Microsoft.AspNetCore.Mvc;
using laptoponline.Models;

namespace laptoponline.Controllers
{
    [Route("api/nhanvien")]
    [ApiController]
    public class NhanVienController : ControllerBase
    {
        private readonly AppDbContext _context;

        public NhanVienController(AppDbContext context)
        {
            _context = context;
        }

        // GET all
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.NhanViens.ToList());
        }

        // GET by id
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var nv = _context.NhanViens.Find(id);
            if (nv == null) return NotFound();
            return Ok(nv);
        }

        // POST
        [HttpPost]
        public IActionResult Create(NhanVien nv)
        {
            _context.NhanViens.Add(nv);
            _context.SaveChanges();
            return Ok(nv);
        }

        // PUT
        [HttpPut("{id}")]
        public IActionResult Update(int id, NhanVien nv)
        {
            var data = _context.NhanViens.Find(id);
            if (data == null) return NotFound();

            data.TenNV = nv.TenNV;
            data.SoDienThoai = nv.SoDienThoai;
            data.DiaChi = nv.DiaChi;
            data.MaTaiKhoan = nv.MaTaiKhoan;

            _context.SaveChanges();
            return Ok(data);
        }

        // DELETE
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var nv = _context.NhanViens.Find(id);
            if (nv == null) return NotFound();

            _context.NhanViens.Remove(nv);
            _context.SaveChanges();
            return Ok();
        }
    }
}