using Microsoft.EntityFrameworkCore;
using QLThuVien.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<QLThuVienContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Custom routes
app.MapControllerRoute(
    name: "thongkesachmuon",
    pattern: "nha-xuat-ban/thong-ke-sach-muon",
    defaults: new { controller = "NhaXuatBan", action = "ThongKeSachMuon" });

app.MapControllerRoute(
    name: "phieumuon",
    pattern: "phieu-muon/{id?}",
    defaults: new { controller = "PhieuMuon", action = "Details" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
