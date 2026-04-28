using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLThuVien.Data;
using QLThuVien.Models.ViewModels;

namespace QLThuVien.Controllers
{
    public class NhaXuatBanController : Controller
    {
        private readonly QLThuVienContext _context;

        public NhaXuatBanController(QLThuVienContext context)
        {
            _context = context;
        }

        // GET: /nha-xuat-ban/thong-ke-sach-muon  - Query 1
        public async Task<IActionResult> ThongKeSachMuon()
        {
            // Đếm số sách đang được mượn (có trong CHITIETPHIEUMUON) theo NXB
            var result = await _context.Nhaxuatbans
                .Select(nxb => new ThongKeSachMuonViewModel
                {
                    MaNXB = nxb.MaNXB,
                    TenNXB = nxb.TenNXB,
                    SoLuongSachDangMuon = nxb.Sachs
                        .SelectMany(s => s.Chitietphieumuons)
                        .Select(c => c.MaSach)
                        .Distinct()
                        .Count()
                })
                .OrderByDescending(x => x.SoLuongSachDangMuon)
                .ToListAsync();

            return View(result);
        }
    }
}
