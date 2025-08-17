namespace AEROPUERTO.SHARED
{
    public class BoletoDto
    {
        public int IdBoleto { get; set; }
        public int IdVuelo { get; set; }
        public int IdPasajero { get; set; }
        public string Asiento { get; set; } = "";
        public decimal Precio { get; set; }
        public DateTime FechaCompra { get; set; }
        public string Estado { get; set; } = "";
        public string FormaPago { get; set; } = "";
        public string CodigoReserva { get; set; } = "";

        // Solo para mostrar en la UI (joins)
        public string? NumeroVuelo { get; set; }
        public string? PasajeroNombre { get; set; }
    }

    public class VueloMinDto
    {
        public int IdVuelo { get; set; }
        public string NumeroVuelo { get; set; } = "";
    }

    public class PasajeroMinDto
    {
        public int IdPasajero { get; set; }
        public string NombreCompleto { get; set; } = "";
    }
}
