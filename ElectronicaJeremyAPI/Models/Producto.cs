using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElectronicaJeremyAPI.Models
{
    [Table("producto")]
    public class Producto
    {
        [Key]
        [StringLength(10)]
        public string? idproducto { get; set; }

        [StringLength(100)]
        public string? nombreprod { get; set; }

        [StringLength(500)]
        public string? descripcionprod { get; set; }

        public decimal precioprod { get; set; }

        [StringLength(20)]
        public string? estadoprod { get; set; }

        [StringLength(50)]
        public string? tipoprod { get; set; }
    }
}