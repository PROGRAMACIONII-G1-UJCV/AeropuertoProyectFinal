using System;
using System.Collections.Generic;

namespace AEROPUERTO.API.Models;

public partial class Mantenimiento
{
    public int IdMantenimiento { get; set; }

    public int IdAvion { get; set; }

    public DateOnly Fecha { get; set; }

    public string Tipo { get; set; } = null!;

    public string? Descripcion { get; set; }

    public decimal? Costo { get; set; }

    public string? Responsable { get; set; }

    public string Estado { get; set; } = null!;

    public DateOnly? ProximoServicio { get; set; }

    public virtual Aviones IdAvionNavigation { get; set; } = null!;
}
