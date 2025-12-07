using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ElectronicaJeremyAPI.Models
{
    [Table("reparacion")]
    public class Reparacion
    {
        [Key]
        [StringLength(10)]
        public string? idreparacion { get; set; }

        [StringLength(100)]
        public string nombrecliente { get; set; }

        [StringLength(20)]
        public string telcliente { get; set; }

        [StringLength(50)]
        public string marcaequipo { get; set; }

        public DateTime fechadiagnostico { get; set; }
        public DateTime? fechaaprobacion { get; set; }
        public DateTime? fechaentrega { get; set; }

        [StringLength(20)]
        public string estadoreparacion { get; set; }

        public decimal costoreparacion { get; set; }
        public decimal costorevision { get; set; }

        [StringLength(10)]
        public string? idingreso { get; set; }
    }
}
