using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElectronicaJeremyAPI.Models
{
    [Table("distrib_ganancia")]
    public class ConfigGanancias
    {
        [Key]
        [Column("idganancia")]
        public int IdGanancia { get; set; }

        [Column("porcentajetaller")]
        public decimal PorcentajeTaller { get; set; }

        [Column("porcentajeempleado")]
        public decimal PorcentajeEmpleado { get; set; }

        [Column("estadodistribucion")]
        public bool EstadoDistribucion { get; set; }

        [Column("fechaconfig")]
        public DateTime FechaConfig { get; set; }

        [Column("iduser")]
        [StringLength(10)]
        public string IdUser { get; set; } = string.Empty;
    }
}
