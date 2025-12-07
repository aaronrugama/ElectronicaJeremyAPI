using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElectronicaJeremyAPI.Models
{
    [Table("rol")]
    public class Rol
    {
        [Key]
        public int idrol { get; set; }

        [StringLength(50)]
        public string nombrerol { get; set; }
    }
}
