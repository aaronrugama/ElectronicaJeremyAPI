using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ElectronicaJeremyAPI.Models
{
    [Table("detalleventa")]
    public class DetalleVenta
    {
        [Key]
        public int iddetalle { get; set; }

        public decimal preciounitario { get; set; }

        public int cantidad { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public decimal subtotal { get; set; }

        [Required]
        [StringLength(10)]
        public string idproducto { get; set; }

        [Required]
        [StringLength(10)]
        public string idventa { get; set; }

        [ForeignKey("idproducto")]
        public virtual Producto Producto { get; set; }

        [JsonIgnore]
        [ForeignKey("idventa")]
        public virtual Venta Venta { get; set; }
    }
}