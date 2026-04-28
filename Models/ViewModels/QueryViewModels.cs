namespace QLThuVien.Models.ViewModels
{
    public class ThongKeSachMuonViewModel
    {
        public string MaNXB { get; set; } = null!;
        public string TenNXB { get; set; } = null!;
        public int SoLuongSachDangMuon { get; set; }
    }

    public class PhieuMuonChiTietViewModel
    {
        public int MaPhieuMuon { get; set; }
        public DateTime? NgayMuon { get; set; }
        public string? TenDocGia { get; set; }
        public List<SachMuonItem> DanhSachSach { get; set; } = new();
    }

    public class SachMuonItem
    {
        public int MaSach { get; set; }
        public string? TenSach { get; set; }
        public string? AnhBia { get; set; }
        public string? TenNXB { get; set; }
    }
}
