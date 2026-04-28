using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QLThuVien.Data;
using QLThuVien.Models;
using QLThuVien.Models.ViewModels;

namespace QLThuVien.Controllers
{
    public class PhieuMuonController : Controller
    {
        private readonly QLThuVienContext _context;

        public PhieuMuonController(QLThuVienContext context)
        {
            _context = context;
        }

        // GET: /PhieuMuon  - Danh sách phiếu mượn
        public async Task<IActionResult> Index()
        {
            var phieus = await _context.Phieumuonsachs
                .Include(p => p.Docgia)
                .OrderByDescending(p => p.NgayMuon)
                .ToListAsync();
            return View(phieus);
        }

        // GET: /PhieuMuon/Tao - Form lập phiếu mượn mới
        public IActionResult Tao()
        {
            ViewBag.MaDocGia = new SelectList(_context.Docgias, "MaDocGia", "HoTenDocGia");
            ViewBag.DanhSachSach = _context.Sachs
                .Include(s => s.Nhaxuatban)
                .OrderBy(s => s.TenSach)
                .ToList();
            return View();
        }

        // POST: /PhieuMuon/Tao
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Tao(int MaDocGia, DateTime NgayMuon, List<int> SachDaChon)
        {
            if (SachDaChon == null || SachDaChon.Count == 0)
            {
                ModelState.AddModelError("", "Vui lòng chọn ít nhất một cuốn sách.");
                ViewBag.MaDocGia = new SelectList(_context.Docgias, "MaDocGia", "HoTenDocGia", MaDocGia);
                ViewBag.DanhSachSach = _context.Sachs.Include(s => s.Nhaxuatban).OrderBy(s => s.TenSach).ToList();
                return View();
            }

            var phieu = new Phieumuonsach
            {
                MaDocGia = MaDocGia,
                NgayMuon = NgayMuon,
            };
            _context.Phieumuonsachs.Add(phieu);
            await _context.SaveChangesAsync();

            foreach (var maSach in SachDaChon)
            {
                _context.Chitietphieumuons.Add(new Chitietphieumuon
                {
                    MaPhieuMuon = phieu.MaPhieuMuon,
                    MaSach = maSach
                });
            }
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Tạo phiếu mượn PM{phieu.MaPhieuMuon:D3} thành công!";
            return RedirectToAction("Details", new { id = phieu.MaPhieuMuon });
        }

        // GET: /phieu-muon/{id}  - Query 2
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Index));

            var phieu = await _context.Phieumuonsachs
                .Include(p => p.Docgia)
                .Include(p => p.Chitietphieumuons)
                    .ThenInclude(c => c.Sach)
                        .ThenInclude(s => s!.Nhaxuatban)
                .FirstOrDefaultAsync(p => p.MaPhieuMuon == id);

            if (phieu == null) return NotFound();

            var vm = new PhieuMuonChiTietViewModel
            {
                MaPhieuMuon = phieu.MaPhieuMuon,
                NgayMuon = phieu.NgayMuon,
                TenDocGia = phieu.Docgia?.HoTenDocGia,
                DanhSachSach = phieu.Chitietphieumuons.Select(c => new SachMuonItem
                {
                    MaSach = c.MaSach,
                    TenSach = c.Sach?.TenSach,
                    AnhBia = c.Sach?.AnhBia,
                    TenNXB = c.Sach?.Nhaxuatban?.TenNXB
                }).ToList()
            };

            return View(vm);
        }
    }
}
