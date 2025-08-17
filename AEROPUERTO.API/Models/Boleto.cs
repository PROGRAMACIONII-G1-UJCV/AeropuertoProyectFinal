using AEROPUERTO.API.Models;

public partial class Boleto
{
    public int IdBoleto { get; set; }
    public int IdVuelo { get; set; }
    public int IdPasajero { get; set; }
    public string Asiento { get; set; } = null!;
    public decimal Precio { get; set; }
    public DateTime FechaCompra { get; set; }
    public string Estado { get; set; } = null!;
    public string FormaPago { get; set; } = null!;
    public string CodigoReserva { get; set; } = null!;

    public virtual Vuelo IdVueloNavigation { get; set; } = null!;
    public virtual Pasajero IdPasajeroNavigation { get; set; } = null!;

    // 👉 ESTA colección es la que pide el mapeo:
    public virtual ICollection<Equipaje> Equipajes { get; set; } = new List<Equipaje>();
}
