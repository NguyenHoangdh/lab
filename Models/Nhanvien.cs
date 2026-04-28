using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLThuVien.Models
{
    [Table("NHANVIEN")]
    public class Nhanvien
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaNhanVien { get; set; }

        [StringLength(50)]
        [Display(Name = "Họ tên nhân viên")]
        public string? HoTenNhanVien { get; set; }

        [Display(Name = "Ngày sinh")]
        public DateTime? NgaySinh { get; set; }

        [StringLength(50)]
        [Display(Name = "Địa chỉ")]
        public string? DiaChi { get; set; }

        [StringLength(15)]
        [Display(Name = "Điện thoại")]
        public string? DienThoai { get; set; }

        [Display(Name = "Bằng cấp")]
        public int? MaBangCap { get; set; }

        [ForeignKey("MaBangCap")]
        public Bangcap? Bangcap { get; set; }

        public ICollection<Phieuthutien> Phieuthutiens { get; set; } = new List<Phieuthutien>();
    }
}
