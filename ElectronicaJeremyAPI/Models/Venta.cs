using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElectronicaJeremyAPI.Models
{
    [Table("venta")]
    public class Venta
    {
        [Key]
        [StringLength(10)]
        public string idventa { get; set; }

        [Required]
        [StringLength(10)]
        public string idingreso { get; set; }

        [ForeignKey("idingreso")]
        public virtual Ingreso Ingreso { get; set; }

        public virtual ICollection<DetalleVenta> DetalleVentas { get; set; } = new List<DetalleVenta>();
    }
}