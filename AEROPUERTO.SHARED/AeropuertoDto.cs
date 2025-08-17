using System.ComponentModel.DataAnnotations;

namespace AEROPUERTO.SHARED
{
    public class AeropuertoDto
    {
        public int IdAeropuerto { get; set; }

        [Required(ErrorMessage = "El nombre del aeropuerto es obligatorio.")]
        [StringLength(100, ErrorMessage = "Máximo 100 caracteres.")]
        public string Nombre { get; set; } = "";

        [Required(ErrorMessage = "La ciudad es obligatoria.")]
        [StringLength(50, ErrorMessage = "Máximo 50 caracteres.")]
        public string Ciudad { get; set; } = "";

        [Required(ErrorMessage = "El país es obligatorio.")]
        [StringLength(50, ErrorMessage = "Máximo 50 caracteres.")]
        public string Pais { get; set; } = "";

        [StringLength(150, ErrorMessage = "Máximo 150 caracteres.")]
        public string? Direccion { get; set; }

        [StringLength(20, ErrorMessage = "Máximo 20 caracteres.")]
        public string? Telefono { get; set; }

        [EmailAddress(ErrorMessage = "Formato de email inválido.")]
        [StringLength(50, ErrorMessage = "Máximo 50 caracteres.")]
        public string? Email { get; set; }

        [RegularExpression(@"^[A-Z]{3}$", ErrorMessage = "El código IATA debe tener exactamente 3 letras mayúsculas.")]
        public string? CodigoIATA { get; set; }

        [RegularExpression(@"^[A-Z]{4}$", ErrorMessage = "El código ICAO debe tener exactamente 4 letras mayúsculas.")]
        public string? CodigoICAO { get; set; }
    }
}