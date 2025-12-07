namespace ElectronicaJeremyAPI.DTOs
{
    public class ReparacionDTO
    {
        public string nombrecliente { get; set; }
        public string telcliente { get; set; }
        public string marcaequipo { get; set; }
        public DateTime fechadiagnostico { get; set; }
        public DateTime? fechaaprobacion { get; set; }
        public DateTime? fechaentrega { get; set; }
        public string estadoreparacion { get; set; }
        public decimal costoreparacion { get; set; }
        public decimal costorevision { get; set; }
        public string iduser { get; set; }
    }
}
