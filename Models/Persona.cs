using _02_razor.Validators;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using _02_razor.Extra;
using System.Diagnostics.CodeAnalysis;

namespace _02_razor.Models
{
    public class Persona : IValidatableObject
    {
        [Key]
        public int ID { get; set; }

        [DisplayName("Nombre(s)")]
        [Required(ErrorMessage = "El nombre es obligatorio", AllowEmptyStrings = false)]
        [VocalConsonante]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Longitud inválida del nombre")]
        [RegularExpression(@"^[a-zA-ZÁ-ÿ\u00f1\u00d1&]+(\s+[a-zA-ZÁ-ÿ\u00f1\u00d1&]+)*$", ErrorMessage = "El nombre solo puede contener letras, espacios y &")]
        public string? Nombre { get; set; }

        [DisplayName("Primer Apellido")]
        [VocalConsonante]
        [StringLength(50, ErrorMessage = "Longitud inválida del primer apellido")]
        [RegularExpression(@"^[a-zA-ZÁ-ÿ\u00f1\u00d1&]+(\s+[a-zA-ZÁ-ÿ\u00f1\u00d1&]+)*$", ErrorMessage = "El primer apellido solo puede contener letras, espacios y &")]
        public string? Ap1 { get; set; }

        [DisplayName("Segundo Apellido")]
        [VocalConsonante]
        [StringLength(50, ErrorMessage = "Longitud inválida del segundo apellido")]
        [RegularExpression(@"^[a-zA-ZÁ-ÿ\u00f1\u00d1&]+(\s+[a-zA-ZÁ-ÿ\u00f1\u00d1&]+)*$", ErrorMessage = "El segundo apellido solo puede contener letras, espacios y &")]
        public string? Ap2 { get; set; }

        [DisplayName("F. Nacimiento")]
        [DataType(DataType.Date, ErrorMessage = "Formato inválido en la fecha")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "La fecha de nacimiento es obligatoria")]
        public DateTime FechaNacimiento { get; set; }

        [Required(ErrorMessage = "El género es obligatorio")]
        [DisplayName("Género")]
        [DefaultValue(Generos.Femenino)]
        public Generos Genero { get; set; }

        [Required(ErrorMessage = "El estado es obligatorio")]
        [DisplayName("Estado")]
        public string Estado { get; set; } = string.Empty;

        public enum Generos
        {
            Masculino,
            Femenino, 
            Indefinido 
        }
        public string getGenero(Generos g)
        {
            switch(g)
            {
                case Generos.Masculino:
                    return "H";
                case Generos.Femenino:
                    return "M";
                default: 
                    return "X"; // Indefinido

            }

        }
        [StringLength(2, ErrorMessage = "Longitud del estado invalido")]
        [NotNull]
        [Required(ErrorMessage = "El estado es obligatorio", AllowEmptyStrings = false)]


        public static readonly Dictionary<string, string> Estados = new()
        {
            {"AS", "Aguascalientes"},
            {"BC", "Baja California"},
            {"BS", "Baja California Sur"},
            {"CC", "Campeche"},
            {"CS", "Chiapas"},
            {"CH", "Chihuahua"},
            {"DF", "Ciudad de México"},
            {"CL", "Coahuila"},
            {"CM", "Colima"},
            {"DG", "Durango"},
            {"GT", "Guanajuato"},
            {"GR", "Guerrero"},
            {"HG", "Hidalgo"},
            {"JC", "Jalisco"},
            {"MC", "México"},
            {"MN", "Michoacán"},
            {"MS", "Morelos"},
            {"NT", "Nayarit"},
            {"NL", "Nuevo León"},
            {"OC", "Oaxaca"},
            {"PL", "Puebla"},
            {"QO", "Querétaro"},
            {"QR", "Quintana Roo"},
            {"SP", "San Luis Potosí"},
            {"SL", "Sinaloa"},
            {"SR", "Sonora"},
            {"TC", "Tabasco"},
            {"TS", "Tamaulipas"},
            {"TL", "Tlaxcala"},
            {"VZ", "Veracruz"},
            {"YN", "Yucatán"},
            {"ZS", "Zacatecas"}
        };

        [StringLength(10, ErrorMessage = "Error desconocido")]
        [ScaffoldColumn(false)]
        public string RFC10 { get; set; } = string.Empty;

        [StringLength(3, ErrorMessage = "Error desconocido H")]
        [ScaffoldColumn(false)]
        public string RFCHomoClave { get; set; } = string.Empty;

        [StringLength(18, ErrorMessage = "Error desconocido C")]
        [ScaffoldColumn(false)]
        public string CURP { get; set; } = string.Empty;

        public string RFC() => RFC10 + RFCHomoClave;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (string.IsNullOrWhiteSpace(Ap1) && string.IsNullOrWhiteSpace(Ap2))
            {
                yield return new ValidationResult(
                    "Debe proporcionar al menos un apellido",
                    new[] { nameof(Ap1), nameof(Ap2) });
            }

            if (FechaNacimiento >= DateTime.Today || FechaNacimiento < new DateTime(1900, 1, 1))
            {
                yield return new ValidationResult(
                    "La fecha de nacimiento debe ser menor a hoy y mayor o igual a 01/01/1900",
                    new[] { nameof(FechaNacimiento) });
            }

            if (string.IsNullOrWhiteSpace(Estado) || string.IsNullOrWhiteSpace(ReglasRFC.NormalizarEstadoClave(Estado)))
            {
                yield return new ValidationResult(
                    "Debe seleccionar una clave de estado válida",
                    new[] { nameof(Estado) });
            }
        }
    }
}
