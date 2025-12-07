using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElectronicaJeremyAPI.Models
{
    [Table("usuario")]
    public class Usuarios
    {
        [Key]
        public string iduser { get; set; }
        [StringLength(100)]
        public string nombreuser { get; set; }
        [StringLength(30)]
        public string cedulauser { get; set; }
        [StringLength(150)]
        public string direccionuser { get; set; }
        [StringLength(100)]
        public string correouser { get; set; }
        [StringLength(200)]
        public string contrasenauser { get; set; }
        public int intentosuser { get; set; }
        public bool estadouser { get; set; }
        public int idrol { get; set; }
    }
}
