using Microsoft.AspNetCore.Mvc;
using laptoponline.Models;

namespace laptoponline.Controllers
{
    [Route("api/chitietdonhang")]
    [ApiController]
    public class ChiTietDonHangController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ChiTietDonHangController(AppDbContext context)
        {
            _context = context;
        }

        // GET
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.ChiTietDonHangs.ToList());
        }

        // POST: thêm sản phẩm vào đơn
        [HttpPost]
        public IActionResult Add(ChiTietDonHang ct)
        {
            _context.ChiTietDonHangs.Add(ct);
            _context.SaveChanges();
            return Ok(ct);
        }

        // GET theo đơn
        [HttpGet("{maDon}")]
        public IActionResult GetByDon(int maDon)
        {
            var list = _context.ChiTietDonHangs.Where(x => x.MaDon == maDon).ToList();
            return Ok(list);
        }
    }
}