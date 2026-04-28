using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLThuVien.Models
{
    [Table("SACH")]
    public class Sach
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaSach { get; set; }

        [StringLength(100)]
        [Display(Name = "Tên sách")]
        public string? TenSach { get; set; }

        [StringLength(255)]
        [Display(Name = "Ảnh bìa")]
        public string? AnhBia { get; set; }

        [StringLength(30)]
        public string? ISBN { get; set; }

        [StringLength(100)]
        [Display(Name = "Tác giả")]
        public string? TacGia { get; set; }

        [Display(Name = "Năm xuất bản")]
        public int? NamXuatBan { get; set; }

        [StringLength(7)]
        [Display(Name = "Nhà xuất bản")]
        public string? MaNXB { get; set; }

        [Display(Name = "Trị giá")]
        public double? TriGia { get; set; }

        [Display(Name = "Ngày nhập")]
        public DateTime? NgayNhap { get; set; }

        [ForeignKey("MaNXB")]
        public Nhaxuatban? Nhaxuatban { get; set; }

        public ICollection<Chitietphieumuon> Chitietphieumuons { get; set; } = new List<Chitietphieumuon>();
    }
}
