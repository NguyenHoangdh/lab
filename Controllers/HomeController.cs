using Microsoft.AspNetCore.Mvc;
using QLThuVien.Models;

namespace QLThuVien.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        // 1.3 - Trang giới thiệu nhóm
        public IActionResult About()
        {
            var members = new List<GroupMember>
            {
                new GroupMember { MaSV = "2001234567", HoTen = "Nguyễn Văn A", Email = "2001234567@student.hcmue.edu.vn", VaiTro = "Nhóm trưởng" },
                new GroupMember { MaSV = "2001234568", HoTen = "Trần Thị B",   Email = "2001234568@student.hcmue.edu.vn", VaiTro = "Thành viên" },
                new GroupMember { MaSV = "2001234569", HoTen = "Lê Văn C",     Email = "2001234569@student.hcmue.edu.vn", VaiTro = "Thành viên" },
            };
            ViewBag.TenNhom = "Nhóm 01";
            ViewBag.MonHoc = "Lập trình Web";
            ViewBag.GiaoVien = "Thầy / Cô ...";
            return View(members);
        }

        public IActionResult Error()
        {
            return View();
        }
    }

    public class GroupMember
    {
        public string MaSV { get; set; } = "";
        public string HoTen { get; set; } = "";
        public string Email { get; set; } = "";
        public string VaiTro { get; set; } = "";
    }
}
