using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLThuVien.Models
{
    [Table("PHIEUMUONSACH")]
    public class Phieumuonsach
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaPhieuMuon { get; set; }

        [Display(Name = "Ngày mượn")]
        public DateTime? NgayMuon { get; set; }

        [Display(Name = "Độc giả")]
        public int? MaDocGia { get; set; }

        [ForeignKey("MaDocGia")]
        public Docgia? Docgia { get; set; }

        public ICollection<Chitietphieumuon> Chitietphieumuons { get; set; } = new List<Chitietphieumuon>();
    }
}
