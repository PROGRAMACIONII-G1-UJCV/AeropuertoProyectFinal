public partial class Equipaje
{
    public int IdEquipaje { get; set; }
    public int IdBoleto { get; set; }
    public string? Descripcion { get; set; }
    public string? Estado { get; set; }
    public TimeOnly HoraRegistro { get; set; }  // o DateTime si así lo tienes
    public string? Observaciones { get; set; }
    public decimal Peso { get; set; }
    public string? Tipo { get; set; }
    public string? Ubicacion { get; set; }

    public virtual Boleto IdBoletoNavigation { get; set; } = null!;
}
