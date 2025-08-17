using System;
using System.Collections.Generic;

namespace AEROPUERTO.API.Models;

public partial class Aerolinea
{
    public int IdAerolinea { get; set; }

    public string Nombre { get; set; } = null!;

    public string PaisOrigen { get; set; } = null!;

    public int? AñoFundacion { get; set; }

    public string? SitioWeb { get; set; }

    public string? Telefono { get; set; }

    public string? Email { get; set; }

    public string? Direccion { get; set; }

    public bool Estado { get; set; }

    public virtual ICollection<Aviones> Aviones { get; set; } = new List<Aviones>();
}
