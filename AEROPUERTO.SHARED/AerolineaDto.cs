using System.ComponentModel.DataAnnotations;

namespace AEROPUERTO.SHARED
{
    public class AerolineaDto
    {
        public int IdAerolinea { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100, ErrorMessage = "Máximo 100 caracteres.")]
        public string Nombre { get; set; } = "";

        [Required(ErrorMessage = "El país de origen es obligatorio.")]
        [StringLength(50, ErrorMessage = "Máximo 50 caracteres.")]
        public string PaisOrigen { get; set; } = "";

        [Range(1901, 2100, ErrorMessage = "El año de fundación debe ser mayor a 1900 y no superar el actual.")]
        public int AñoFundacion { get; set; }

        [StringLength(100, ErrorMessage = "Máximo 100 caracteres.")]
        public string? SitioWeb { get; set; }

        [StringLength(20, ErrorMessage = "Máximo 20 caracteres.")]
        public string? Telefono { get; set; }

        [EmailAddress(ErrorMessage = "Formato de email inválido.")]
        [StringLength(50, ErrorMessage = "Máximo 50 caracteres.")]
        public string? Email { get; set; }

        [StringLength(150, ErrorMessage = "Máximo 150 caracteres.")]
        public string? Direccion { get; set; }

        public bool Estado { get; set; } = true;
    }
}