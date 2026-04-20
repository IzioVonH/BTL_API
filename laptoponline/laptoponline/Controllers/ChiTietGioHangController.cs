using Microsoft.AspNetCore.Mvc;
using laptoponline.Models;

namespace laptoponline.Controllers
{
    [Route("api/chitietgiohang")]
    [ApiController]
    public class ChiTietGioHangController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ChiTietGioHangController(AppDbContext context)
        {
            _context = context;
        }

        // GET
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.ChiTietGioHangs.ToList());
        }

        // POST: thêm sản phẩm vào giỏ
        [HttpPost]
        public IActionResult Add(ChiTietGioHang ct)
        {
            _context.ChiTietGioHangs.Add(ct);
            _context.SaveChanges();
            return Ok(ct);
        }

        // DELETE: xoá sản phẩm khỏi giỏ
        [HttpDelete]
        public IActionResult Delete(int maGioHang, int maSP)
        {
            var item = _context.ChiTietGioHangs
                .FirstOrDefault(x => x.MaGioHang == maGioHang && x.MaSP == maSP);

            if (item == null) return NotFound();

            _context.ChiTietGioHangs.Remove(item);
            _context.SaveChanges();

            return Ok();
        }
    }
}