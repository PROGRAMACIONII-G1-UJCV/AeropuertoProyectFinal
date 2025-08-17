using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;// para campos requeridos

namespace AEROPUERTO.SHARED
{
    public class PasajeroDto
    {

        public int IdPasajero { get; set; }

        public string Nombre { get; set; } = null!;

        public string Apellido { get; set; } = null!;

        public string? Pasaporte { get; set; }

        public string Nacionalidad { get; set; } = null!;

        public string? Email { get; set; }

        public string? Telefono { get; set; }

        public DateOnly FechaNacimiento { get; set; }

        public bool Estado { get; set; }




    }
}
