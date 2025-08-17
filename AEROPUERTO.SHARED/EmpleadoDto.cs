using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AEROPUERTO.SHARED
{
    public class EmpleadoDto
    {
        public int IdEmpleado { get; set; }
        public string Nombre { get; set; } = "";
        public string Apellido { get; set; } = "";

        public int Edad { get; set; }              // <--- ESTA PROPIEDAD ES LA QUE FALTA

        public string Cargo { get; set; } = "";
        public int IdAeropuerto { get; set; }
        public string? AeropuertoNombre { get; set; }

        public DateTime FechaIngreso { get; set; } // UI/DTO trabaja con DateTime

        public string? Email { get; set; }
        public string? Telefono { get; set; }
        public bool Estado { get; set; }
    }
}
