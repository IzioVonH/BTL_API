using Microsoft.AspNetCore.Mvc;
using laptoponline.Models;

namespace laptoponline.Controllers
{
    [Route("api/donhang")]
    [ApiController]
    public class DonHangController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DonHangController(AppDbContext context)
        {
            _context = context;
        }

        // GET: tất cả đơn hàng
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.DonHangs.ToList());
        }

        // GET: theo khách hàng
        [HttpGet("khachhang/{idKH}")]
        public IActionResult GetByKhachHang(int idKH)
        {
            var list = _context.DonHangs.Where(x => x.MaKH == idKH).ToList();
            return Ok(list);
        }

        // POST: tạo đơn hàng
        [HttpPost]
        public IActionResult Create(DonHang dh)
        {
            dh.NgayDat = DateTime.Now;
            dh.TrangThai = "CHO_XAC_NHAN";

            _context.DonHangs.Add(dh);
            _context.SaveChanges();

            return Ok(dh);
        }

        // PUT: cập nhật trạng thái
        [HttpPut("{id}")]
        public IActionResult UpdateStatus(int id, string status)
        {
            var dh = _context.DonHangs.Find(id);
            if (dh == null) return NotFound();

            dh.TrangThai = status;
            _context.SaveChanges();

            return Ok(dh);
        }
    }
}