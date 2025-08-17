using System;
using System.Collections.Generic;

namespace AEROPUERTO.API.Models;

public partial class Empleado
{
    public int IdEmpleado { get; set; }
    public string Nombre { get; set; } = null!;
    public string Apellido { get; set; } = null!;
    public int Edad { get; set; }                 // <-- AÑADE ESTO
    public string Cargo { get; set; } = null!;
    public int IdAeropuerto { get; set; }
    public DateOnly FechaIngreso { get; set; }
    public string? Email { get; set; }
    public string? Telefono { get; set; }
    public bool Estado { get; set; }

    public virtual Aeropuerto IdAeropuertoNavigation { get; set; } = null!;
}

