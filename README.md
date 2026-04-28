# QLThuVien - Hệ Thống Quản Lý Thư Viện

ASP.NET Core MVC 8.0 + Entity Framework Core (Database First) + SQL Server

---

## Cấu trúc Project

```
QLThuVien/
├── Controllers/
│   ├── HomeController.cs          # Index, About (1.3)
│   ├── SachController.cs          # CRUD sách (2.1)
│   ├── PhieuMuonController.cs     # Lập phiếu mượn (2.2) + Query 2 (3.2)
│   └── NhaXuatBanController.cs    # Query 1 (3.1)
├── Data/
│   └── QLThuVienContext.cs        # DbContext - Database First
├── Models/
│   ├── Bangcap.cs
│   ├── Nhaxuatban.cs
│   ├── Sach.cs
│   ├── Docgia.cs
│   ├── Nhanvien.cs
│   ├── Phieumuonsach.cs
│   ├── Chitietphieumuon.cs
│   ├── Phieuthutien.cs
│   └── ViewModels/
│       └── QueryViewModels.cs
├── Views/
│   ├── Home/Index.cshtml, About.cshtml
│   ├── Sach/Index.cshtml, Create.cshtml, Edit.cshtml
│   ├── PhieuMuon/Index.cshtml, Tao.cshtml, Details.cshtml
│   ├── NhaXuatBan/ThongKeSachMuon.cshtml
│   └── Shared/_Layout.cshtml
└── wwwroot/
    ├── css/site.css
    ├── js/site.js
    └── images/books/          ← ảnh bìa upload lưu ở đây
```

---

## Hướng Dẫn Cài Đặt

### Bước 1 – Tạo CSDL SQL Server

1. Mở **SQL Server Management Studio (SSMS)**
2. Chạy file `QLThuVienScript.sql` do thầy cung cấp:
   - File → Open → `QLThuVienScript.sql`
   - Nhấn **Execute (F5)**
3. Kiểm tra database `QLTHUVI EN` đã tạo thành công.

### Bước 2 – Cấu hình Connection String

Mở `appsettings.json`, chỉnh sửa connection string cho phù hợp:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=QLTHUVI EN;Trusted_Connection=True;"
}
```

> Nếu dùng SQL Server Express: `Server=.\\SQLEXPRESS;Database=QLTHUVI EN;Trusted_Connection=True;`  
> Nếu dùng SQL Server đầy đủ: `Server=localhost;Database=QLTHUVI EN;Trusted_Connection=True;`

### Bước 3 – Restore / Build Project

```bash
cd QLThuVien
dotnet restore
dotnet build
```

### Bước 4 – Chạy Project

```bash
dotnet run
```

Truy cập: `https://localhost:5001` hoặc `http://localhost:5000`

---

## Scaffold EF Core (Database First) – Lệnh tham khảo

Nếu thầy yêu cầu scaffold lại từ database:

```bash
# Cài tools (nếu chưa có)
dotnet tool install --global dotnet-ef

# Scaffold từ database
dotnet ef dbcontext scaffold \
  "Server=(localdb)\mssqllocaldb;Database=QLTHUVI EN;Trusted_Connection=True;" \
  Microsoft.EntityFrameworkCore.SqlServer \
  --output-dir Models/Scaffold \
  --context-dir Data \
  --context QLThuVienContext \
  --force
```

---

## Các URL Chính

| URL | Mô tả |
|-----|-------|
| `/` | Trang chủ |
| `/Home/About` | Giới thiệu nhóm (1.3) |
| `/Sach` | Danh sách sách + CRUD (2.1) |
| `/Sach/Create` | Thêm sách mới (có upload ảnh) |
| `/PhieuMuon` | Danh sách phiếu mượn |
| `/PhieuMuon/Tao` | Lập phiếu mượn mới (2.2) |
| `/phieu-muon/{id}` | Chi tiết phiếu mượn - Query 2 (3.2) |
| `/nha-xuat-ban/thong-ke-sach-muon` | Thống kê sách theo NXB - Query 1 (3.1) |

---

## Ghi Chú Quan Trọng

- **Ảnh bìa** upload được lưu vào thư mục `wwwroot/images/books/`
- **Xóa sách**: hiển thị `confirm()` trước khi xóa
- **Sửa sách**: ảnh bìa là tùy chọn – để trống file input thì giữ ảnh cũ
- **Lập phiếu mượn**: chọn nhiều sách bằng cách click vào hàng hoặc checkbox
- **Query 1** đếm số sách **phân biệt** đang mượn (distinct MaSach trong CHITIETPHIEUMUON)

---

## Thông Tin Nhóm

> ⚠️ **Nhớ chỉnh sửa thông tin nhóm trong `HomeController.cs` → action `About`**

```csharp
var members = new List<GroupMember>
{
    new GroupMember { MaSV = "MSSV_CỦA_BẠN", HoTen = "Tên bạn", ... },
    // ...
};
```
