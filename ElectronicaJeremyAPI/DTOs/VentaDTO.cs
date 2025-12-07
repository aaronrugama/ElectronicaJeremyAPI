using System.ComponentModel.DataAnnotations;

namespace ElectronicaJeremyAPI.DTOs
{
    public class VentaDTO
    {
        public string? detalleingreso { get; set; }

        [Required]
        [StringLength(10)]
        public string iduser { get; set; } = string.Empty;

        [Required]
        [MinLength(1, ErrorMessage = "Debe haber al menos un producto en la venta")]
        public List<DetalleVentaDTO> detalles { get; set; } = new List<DetalleVentaDTO>();
    }
}