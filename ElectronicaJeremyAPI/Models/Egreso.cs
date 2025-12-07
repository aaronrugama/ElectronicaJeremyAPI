using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElectronicaJeremyAPI.Models
{
    [Table("egreso")] 
    public class Egreso
    {
        [Key]
        [StringLength(10)]
        public string idegreso { get; set; }
        [Column(TypeName = "text")]
        public string descripcionegreso { get; set; }
        [StringLength(20)]
        public string tipoproveedor { get; set; }
        [Column(TypeName = "numeric(10,2)")]
        public decimal montoegreso { get; set; }
        [Column(TypeName = "date")]
        public DateTime fechaegreso { get; set; }
        [StringLength(10)]
        public string iduser { get; set; }
    }
}
