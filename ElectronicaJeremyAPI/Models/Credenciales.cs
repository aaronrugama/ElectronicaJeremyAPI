using System.ComponentModel.DataAnnotations;

namespace ElectronicaJeremyAPI.Models
{
    public class Credenciales
    {
        [Required]
        [EmailAddress]
        public string? correouser { get; set; }
        [Required]
        public string? contrasenauser { get; set; }
    }
}
