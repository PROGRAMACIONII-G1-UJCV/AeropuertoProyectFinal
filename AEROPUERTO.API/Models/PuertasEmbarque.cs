using System;
using System.Collections.Generic;

namespace AEROPUERTO.API.Models;

public partial class PuertasEmbarque
{
    public int IdPuerta { get; set; }

    public int IdAeropuerto { get; set; }

    public string Numero { get; set; } = null!;

    public string Estado { get; set; } = null!;

    public string? Tipo { get; set; }

    public int? Capacidad { get; set; }

    public string? Observaciones { get; set; }

    public string? Piso { get; set; }

    public string? EstadoAsignacion { get; set; }

    public virtual Aeropuerto IdAeropuertoNavigation { get; set; } = null!;
}
