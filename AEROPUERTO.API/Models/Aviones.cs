using System;
using System.Collections.Generic;

namespace AEROPUERTO.API.Models;

public partial class Aviones
{
    public int IdAvion { get; set; }

    public string Matricula { get; set; } = null!;

    public string Modelo { get; set; } = null!;

    public int Capacidad { get; set; }

    public int AnioFabricacion { get; set; }

    public int IdAerolinea { get; set; }

    public bool Estado { get; set; }

    public string? Tipo { get; set; }

    public DateOnly? UltimoMantenimiento { get; set; }

    public virtual Aerolinea IdAerolineaNavigation { get; set; } = null!;

    public virtual ICollection<Mantenimiento> Mantenimientos { get; set; } = new List<Mantenimiento>();

    public virtual ICollection<Vuelo> Vuelos { get; set; } = new List<Vuelo>();
}
