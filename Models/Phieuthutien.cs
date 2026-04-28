using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLThuVien.Models
{
    [Table("PHIEUTHUTIEN")]
    public class Phieuthutien
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaPhieuThuTien { get; set; }

        [Display(Name = "Số tiền nợ")]
        public double? SoTienNo { get; set; }

        [Display(Name = "Số tiền thu")]
        public double? SoTienThu { get; set; }

        [Display(Name = "Độc giả")]
        public int? MaDocGia { get; set; }

        [Display(Name = "Nhân viên")]
        public int? MaNhanVien { get; set; }

        [ForeignKey("MaDocGia")]
        public Docgia? Docgia { get; set; }

        [ForeignKey("MaNhanVien")]
        public Nhanvien? Nhanvien { get; set; }
    }
}
