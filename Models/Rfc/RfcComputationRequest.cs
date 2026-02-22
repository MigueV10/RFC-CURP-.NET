using _02_razor.Models;

namespace _02_razor.Models.Rfc
{
    public class RfcComputationRequest
    {
        public string? Nombre { get; set; }
        public string? ApellidoPaterno { get; set; }
        public string? ApellidoMaterno { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public Persona.Generos Genero { get; set; }
        public string? Estado { get; set; }
    }
}
