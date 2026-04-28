using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLThuVien.Models
{
    [Table("DOCGIA")]
    public class Docgia
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaDocGia { get; set; }

        [StringLength(40)]
        [Display(Name = "Họ tên độc giả")]
        public string? HoTenDocGia { get; set; }

        [Display(Name = "Ngày sinh")]
        public DateTime? NgaySinh { get; set; }

        [StringLength(50)]
        [Display(Name = "Địa chỉ")]
        public string? DiaChi { get; set; }

        [StringLength(30)]
        public string? Email { get; set; }

        [Display(Name = "Ngày lập thẻ")]
        public DateTime? NgayLapThe { get; set; }

        [Display(Name = "Ngày hết hạn")]
        public DateTime? NgayHetHan { get; set; }

        [Display(Name = "Tiền nợ")]
        public double? TienNo { get; set; }

        public ICollection<Phieumuonsach> Phieumuonsachs { get; set; } = new List<Phieumuonsach>();
        public ICollection<Phieuthutien> Phieuthutiens { get; set; } = new List<Phieuthutien>();
    }
}
