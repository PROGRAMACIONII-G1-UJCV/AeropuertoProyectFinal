using System;
using System.Collections.Generic;

namespace AEROPUERTO.API.Models;

public partial class Pasajero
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

    public virtual ICollection<Boleto> Boletos { get; set; } = new List<Boleto>();
}
