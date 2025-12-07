using System.ComponentModel.DataAnnotations;

namespace ElectronicaJeremyAPI.DTOs
{
    public class DetalleVentaDTO
    {
        [Required]
        [StringLength(10)]
        public string idproducto { get; set; } = string.Empty;

        [Required]
        [Range(1, 1000)]
        public int cantidad { get; set; }
    }
}