using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElectronicaJeremyAPI.Models
{
    [Table("ingreso")]
    public class Ingreso
    {
        [Key]
        [StringLength(10)]
        public string idingreso { get; set; }

        [Required]
        [Column(TypeName = "numeric(10,2)")]
        public decimal montoingreso { get; set; }

        [Required]
        public DateTime fechaingreso { get; set; }

        public string detalleingreso { get; set; }

        [Required]
        [StringLength(10)]
        public string iduser { get; set; }
    }
}
