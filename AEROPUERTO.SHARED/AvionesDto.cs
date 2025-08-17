using System.ComponentModel.DataAnnotations;

namespace AEROPUERTO.SHARED
{
    public class AvionDto
    {
        public int IdAvion { get; set; }

        [Required(ErrorMessage = "La matrícula es obligatoria.")]
        [StringLength(15, ErrorMessage = "Máximo 15 caracteres.")]
        public string Matricula { get; set; } = "";

        [Required(ErrorMessage = "El modelo es obligatorio.")]
        [StringLength(50, ErrorMessage = "Máximo 50 caracteres.")]
        public string Modelo { get; set; } = "";

        [Range(1, int.MaxValue, ErrorMessage = "La capacidad debe ser mayor a cero.")]
        public int Capacidad { get; set; }

        [Range(1901, 2100, ErrorMessage = "El año de fabricación debe ser mayor a 1900 y no superar el actual.")]
        public int AnioFabricacion { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una aerolínea.")]
        [Range(1, int.MaxValue, ErrorMessage = "Id de aerolínea inválido.")]
        public int IdAerolinea { get; set; }

        public string? AerolineaNombre { get; set; }

        public bool Estado { get; set; }

        [StringLength(30, ErrorMessage = "Máximo 30 caracteres.")]
        public string? Tipo { get; set; }

        [DataType(DataType.Date)]
        public DateTime? UltimoMantenimiento { get; set; }
    }
}