using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLThuVien.Models
{
    [Table("BANGCAP")]
    public class Bangcap
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaBangCap { get; set; }

        [StringLength(40)]
        public string? TenBangCap { get; set; }

        public ICollection<Nhanvien> Nhanviens { get; set; } = new List<Nhanvien>();
    }
}
