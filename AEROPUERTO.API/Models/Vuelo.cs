using System;
using System.Collections.Generic;

namespace AEROPUERTO.API.Models;

public partial class Vuelo
{
    public int IdVuelo { get; set; }
    public string NumeroVuelo { get; set; } = "";
    public int IdAeropuertoOrigen { get; set; }
    public int IdAeropuertoDestino { get; set; }
    public int IdAvion { get; set; }
    public DateTime HoraSalida { get; set; }     // si en DB son datetime2(0), deja DateTime aquí
    public DateTime HoraLlegada { get; set; }
    public DateOnly FechaVuelo { get; set; }     // <— ALINEADO A DateOnly
    public decimal Precio { get; set; }
    public string Estado { get; set; } = "";
    // (si muestras nombres de aeropuertos o avión, puedes añadir propiedades auxiliares aquí)

    public virtual ICollection<Boleto> Boletos { get; set; } = new List<Boleto>();

    public virtual Aeropuerto IdAeropuertoDestinoNavigation { get; set; } = null!;

    public virtual Aeropuerto IdAeropuertoOrigenNavigation { get; set; } = null!;

    public virtual Aviones IdAvionNavigation { get; set; } = null!;
}
