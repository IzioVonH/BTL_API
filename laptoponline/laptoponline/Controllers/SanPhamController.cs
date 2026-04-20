using laptoponline.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace laptoponline.Controllers
{
    [Route("api/sanpham")]
    [ApiController]
    public class SanPhamController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SanPhamController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/sanpham
        [HttpGet]
        public IActionResult GetAll()
        {
            var data = _context.SanPhams
            .Include(sp => sp.AnhSanPhams)
            .Select(sp => new
            {
                sp.MaSP,
                sp.TenSP,
                sp.GiaBan,

                // lấy ảnh chính
                Anh = sp.AnhSanPhams
                    .Where(a => a.LaAnhChinh)
                    .Select(a => a.DuongDanAnh)
                    .FirstOrDefault()
            })
            .ToList();

            return Ok(data);
        }

        // POST: api/sanpham
        [HttpPost]
        public IActionResult Create(SanPham sp)
        {
            _context.SanPhams.Add(sp);
            _context.SaveChanges();
            return Ok(sp);
        }

        // PUT: api/sanpham/1
        [HttpPut("{id}")]
        public IActionResult Update(int id, SanPham sp)
        {
            var data = _context.SanPhams.Find(id);
            if (data == null) return NotFound();

            data.TenSP = sp.TenSP;
            data.GiaBan = sp.GiaBan;
            data.SoLuongTon = sp.SoLuongTon;

            _context.SaveChanges();
            return Ok(data);
        }

        // DELETE: api/sanpham/1
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var sp = _context.SanPhams.Find(id);
            if (sp == null) return NotFound();

            _context.SanPhams.Remove(sp);
            _context.SaveChanges();
            return Ok();
        }
    }
}