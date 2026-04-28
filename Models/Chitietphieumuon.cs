using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLThuVien.Models
{
    [Table("CHITIETPHIEUMUON")]
    public class Chitietphieumuon
    {
        [Required]
        public int MaSach { get; set; }

        [Required]
        public int MaPhieuMuon { get; set; }

        [ForeignKey("MaSach")]
        public Sach? Sach { get; set; }

        [ForeignKey("MaPhieuMuon")]
        public Phieumuonsach? Phieumuonsach { get; set; }
    }
}
