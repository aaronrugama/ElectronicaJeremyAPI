using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElectronicaJeremyAPI.Models
{
    [Table("reporte")]
    public class Reporte
    {
        [Key]
        [Column ("idreporte")]
        public int idreporte { get; set; }
        [Column("fechareporte")]
        public DateTime fechareporte { get; set; }
        [Column ("totalingreso")]
        public decimal totalingreso { get; set; }
        [Column ("totalegreso")]
        public decimal totalegreso { get; set; }
        [Column ("gananciataller")]
        public decimal gananciataller { get; set; }
        [Column ("gananciaempleado")]
        public decimal gananciaempleado { get; set; }
        [Column ("iduser")]
        public string iduser { get; set; }
        [Column("fechainicio")]
        public DateTime fechainicio { get; set; }
        [Column("fechafin")]
        public DateTime fechafin { get; set; }
        [Column("fechacreacion")]
        public DateTime fechacreacion { get; set; }

    }
}
