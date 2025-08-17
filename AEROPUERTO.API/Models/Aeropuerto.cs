using System;
using System.Collections.Generic;

namespace AEROPUERTO.API.Models;

public partial class Aeropuerto
{
    public int IdAeropuerto { get; set; }

    public string Nombre { get; set; } = null!;

    public string Ciudad { get; set; } = null!;

    public string Pais { get; set; } = null!;

    public string? Direccion { get; set; }

    public string? Telefono { get; set; }

    public string? Email { get; set; }

    public string? CodigoIata { get; set; }

    public string? CodigoIcao { get; set; }

    public virtual ICollection<Empleado> Empleados { get; set; } = new List<Empleado>();

    public virtual ICollection<PuertasEmbarque> PuertasEmbarques { get; set; } = new List<PuertasEmbarque>();

    public virtual ICollection<Vuelo> VueloIdAeropuertoDestinoNavigations { get; set; } = new List<Vuelo>();

    public virtual ICollection<Vuelo> VueloIdAeropuertoOrigenNavigations { get; set; } = new List<Vuelo>();
}
