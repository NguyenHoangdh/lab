using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QLThuVien.Data;
using QLThuVien.Models;

namespace QLThuVien.Controllers
{
    public class SachController : Controller
    {
        private readonly QLThuVienContext _context;
        private readonly IWebHostEnvironment _env;

        public SachController(QLThuVienContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: /Sach
        public async Task<IActionResult> Index()
        {
            var sachs = await _context.Sachs
                .Include(s => s.Nhaxuatban)
                .OrderBy(s => s.TenSach)
                .ToListAsync();
            return View(sachs);
        }

        // GET: /Sach/Create
        public IActionResult Create()
        {
            ViewBag.MaNXB = new SelectList(_context.Nhaxuatbans, "MaNXB", "TenNXB");
            return View();
        }

        // POST: /Sach/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TenSach,ISBN,TacGia,NamXuatBan,MaNXB,TriGia,NgayNhap")] Sach sach, IFormFile? anhBiaFile)
        {
            if (ModelState.IsValid)
            {
                // Upload ảnh bìa
                if (anhBiaFile != null && anhBiaFile.Length > 0)
                {
                    sach.AnhBia = await SaveImageAsync(anhBiaFile);
                }

                _context.Add(sach);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Thêm sách thành công!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.MaNXB = new SelectList(_context.Nhaxuatbans, "MaNXB", "TenNXB", sach.MaNXB);
            return View(sach);
        }

        // GET: /Sach/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var sach = await _context.Sachs.FindAsync(id);
            if (sach == null) return NotFound();

            ViewBag.MaNXB = new SelectList(_context.Nhaxuatbans, "MaNXB", "TenNXB", sach.MaNXB);
            return View(sach);
        }

        // POST: /Sach/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaSach,TenSach,AnhBia,ISBN,TacGia,NamXuatBan,MaNXB,TriGia,NgayNhap")] Sach sach, IFormFile? anhBiaFile)
        {
            if (id != sach.MaSach) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    // Nếu có upload ảnh mới thì thay thế, nếu không giữ nguyên
                    if (anhBiaFile != null && anhBiaFile.Length > 0)
                    {
                        // Xóa ảnh cũ nếu có
                        DeleteImageIfExists(sach.AnhBia);
                        sach.AnhBia = await SaveImageAsync(anhBiaFile);
                    }

                    _context.Update(sach);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Cập nhật sách thành công!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Sachs.Any(e => e.MaSach == sach.MaSach))
                        return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewBag.MaNXB = new SelectList(_context.Nhaxuatbans, "MaNXB", "TenNXB", sach.MaNXB);
            return View(sach);
        }

        // POST: /Sach/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var sach = await _context.Sachs.FindAsync(id);
            if (sach != null)
            {
                DeleteImageIfExists(sach.AnhBia);
                _context.Sachs.Remove(sach);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Xóa sách thành công!";
            }
            return RedirectToAction(nameof(Index));
        }

        // --- Helpers ---
        private async Task<string> SaveImageAsync(IFormFile file)
        {
            var uploadsFolder = Path.Combine(_env.WebRootPath, "images", "books");
            Directory.CreateDirectory(uploadsFolder);
            var uniqueName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var filePath = Path.Combine(uploadsFolder, uniqueName);
            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);
            return "/images/books/" + uniqueName;
        }

        private void DeleteImageIfExists(string? relativePath)
        {
            if (string.IsNullOrEmpty(relativePath)) return;
            var fullPath = Path.Combine(_env.WebRootPath, relativePath.TrimStart('/'));
            if (System.IO.File.Exists(fullPath))
                System.IO.File.Delete(fullPath);
        }
    }
}
