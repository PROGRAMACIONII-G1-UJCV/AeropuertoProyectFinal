using System.ComponentModel.DataAnnotations;

namespace AEROPUERTO.SHARED
{
    public class VueloDto
    {
        public int IdVuelo { get; set; }

        [Required(ErrorMessage = "El número de vuelo es obligatorio.")]
        [StringLength(20, ErrorMessage = "Máximo 20 caracteres.")]
        public string NumeroVuelo { get; set; } = "";

        [Required(ErrorMessage = "Debe seleccionar el aeropuerto de origen.")]
        [Range(1, int.MaxValue, ErrorMessage = "Id de aeropuerto origen inválido.")]
        public int IdAeropuertoOrigen { get; set; }

        [Required(ErrorMessage = "Debe seleccionar el aeropuerto de destino.")]
        [Range(1, int.MaxValue, ErrorMessage = "Id de aeropuerto destino inválido.")]
        public int IdAeropuertoDestino { get; set; }

        [Required(ErrorMessage = "Debe seleccionar el avión.")]
        [Range(1, int.MaxValue, ErrorMessage = "Id de avión inválido.")]
        public int IdAvion { get; set; }

        [Required(ErrorMessage = "Debe ingresar la hora de salida.")]
        public DateTime HoraSalida { get; set; }

        [Required(ErrorMessage = "Debe ingresar la hora de llegada.")]
        public DateTime HoraLlegada { get; set; }

        [Required(ErrorMessage = "Debe ingresar la fecha del vuelo.")]
        public DateOnly FechaVuelo { get; set; }

        [Range(0, 999999.99, ErrorMessage = "El precio debe ser positivo.")]
        public decimal Precio { get; set; }

        [Required(ErrorMessage = "Debe ingresar el estado del vuelo.")]
        [RegularExpression("Programado|En vuelo|Cancelado|Finalizado", ErrorMessage = "Estado inválido.")]
        public string Estado { get; set; } = "";
    }
}