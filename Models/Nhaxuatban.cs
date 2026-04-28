using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLThuVien.Models
{
    [Table("NHAXUATBAN")]
    public class Nhaxuatban
    {
        [Key]
        [StringLength(7)]
        public string MaNXB { get; set; } = null!;

        [Required]
        [StringLength(50)]
        [Display(Name = "Tên NXB")]
        public string TenNXB { get; set; } = null!;

        [Required]
        [Display(Name = "Năm thành lập")]
        public int NamThanhLap { get; set; }

        [Required]
        [StringLength(150)]
        [Display(Name = "Địa chỉ")]
        public string DiaChi { get; set; } = null!;

        public ICollection<Sach> Sachs { get; set; } = new List<Sach>();
    }
}
