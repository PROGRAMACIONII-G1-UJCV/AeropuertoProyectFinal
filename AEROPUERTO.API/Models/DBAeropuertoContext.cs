using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace AEROPUERTO.API.Models;

public partial class DBAeropuertoContext : DbContext
{
    public DBAeropuertoContext()
    {
    }

    public DBAeropuertoContext(DbContextOptions<DBAeropuertoContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Aerolinea> Aerolineas { get; set; }

    public virtual DbSet<Aeropuerto> Aeropuertos { get; set; }

    public virtual DbSet<Aviones> Aviones { get; set; }

    public virtual DbSet<Boleto> Boletos { get; set; }

    public virtual DbSet<Empleado> Empleados { get; set; }

    public virtual DbSet<Equipaje> Equipajes { get; set; }

    public virtual DbSet<Mantenimiento> Mantenimientos { get; set; }

    public virtual DbSet<Pasajero> Pasajeros { get; set; }

    public virtual DbSet<PuertasEmbarque> PuertasEmbarques { get; set; }

    public virtual DbSet<Vuelo> Vuelos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) { }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Aerolinea>(entity =>
        {
            entity.HasKey(e => e.IdAerolinea).HasName("PK__Aeroline__FE89E8DFF36680AC");

            entity.Property(e => e.Direccion)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Estado).HasDefaultValue(true);
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.PaisOrigen)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SitioWeb)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Telefono)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Aeropuerto>(entity =>
        {
            entity.HasKey(e => e.IdAeropuerto).HasName("PK__Aeropuer__02A32F69B92EA46F");

            entity.HasIndex(e => e.CodigoIata, "UQ_Aeropuertos_CodigoIATA").IsUnique();

            entity.HasIndex(e => e.CodigoIcao, "UQ_Aeropuertos_CodigoICAO").IsUnique();

            entity.Property(e => e.Ciudad)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CodigoIata)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("CodigoIATA");
            entity.Property(e => e.CodigoIcao)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("CodigoICAO");
            entity.Property(e => e.Direccion)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Pais)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Telefono)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Aviones>(entity =>
        {
            entity.HasKey(e => e.IdAvion).HasName("PK__Aviones__5CBC7B3F3EF7FACE");

            entity.HasIndex(e => e.IdAerolinea, "IX_Aviones_IdAerolinea");

            entity.HasIndex(e => e.Matricula, "UQ__Aviones__0FB9FB4F71D59F2E").IsUnique();

            entity.Property(e => e.Estado).HasDefaultValue(true);
            entity.Property(e => e.Matricula)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.Modelo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Tipo)
                .HasMaxLength(30)
                .IsUnicode(false);

            // propiedad sql
            entity.Property(e => e.AnioFabricacion)
                  .HasColumnName("AñoFabricacion");

            entity.HasOne(d => d.IdAerolineaNavigation).WithMany(p => p.Aviones)
                .HasForeignKey(d => d.IdAerolinea)
                .HasConstraintName("FK_Aviones_Aerolineas");
        });

        modelBuilder.Entity<Boleto>(entity =>
        {
            entity.HasKey(e => e.IdBoleto);

            entity.Property(e => e.Asiento).HasMaxLength(10).IsUnicode(false);
            entity.Property(e => e.Estado).HasMaxLength(30).IsUnicode(false);
            entity.Property(e => e.FormaPago).HasMaxLength(30).IsUnicode(false);
            entity.Property(e => e.CodigoReserva).HasMaxLength(30).IsUnicode(false);
            entity.Property(e => e.Precio).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.FechaCompra).HasPrecision(0);

            entity.HasOne(d => d.IdPasajeroNavigation)
                  .WithMany(p => p.Boletos)
                  .HasForeignKey(d => d.IdPasajero)
                  .OnDelete(DeleteBehavior.ClientSetNull)
                  .HasConstraintName("FK_Boletos_Pasajeros");

            entity.HasOne(d => d.IdVueloNavigation)
                  .WithMany(p => p.Boletos)
                  .HasForeignKey(d => d.IdVuelo)
                  .OnDelete(DeleteBehavior.ClientSetNull)
                  .HasConstraintName("FK_Boletos_Vuelos");
        });

        modelBuilder.Entity<Empleado>(entity =>
        {
            entity.HasKey(e => e.IdEmpleado).HasName("PK__Empleado__CE6D8B9ED110F883");

            entity.HasIndex(e => e.IdAeropuerto, "IX_Empleados_IdAeropuerto");

            entity.Property(e => e.Apellido)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Cargo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Estado).HasDefaultValue(true);
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Telefono)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.IdAeropuertoNavigation).WithMany(p => p.Empleados)
                .HasForeignKey(d => d.IdAeropuerto)
                .HasConstraintName("FK_Empleados_Aeropuertos");
        });

        modelBuilder.Entity<Equipaje>(entity =>
        {
            entity.HasKey(e => e.IdEquipaje).HasName("PK__Equipaje__B0A41322252039DE");

            entity.ToTable("Equipaje");

            entity.HasIndex(e => e.IdBoleto, "IX_Equipaje_IdBoleto");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Estado)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.HoraRegistro).HasPrecision(0);
            entity.Property(e => e.Observaciones)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Peso).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.Tipo)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Ubicacion)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.IdBoletoNavigation).WithMany(p => p.Equipajes)
                .HasForeignKey(d => d.IdBoleto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Equipaje_Boletos");
        });

        modelBuilder.Entity<Mantenimiento>(entity =>
        {
            entity.HasKey(e => e.IdMantenimiento).HasName("PK__Mantenim__DD1C4417D15EF1B9");

            entity.ToTable("Mantenimiento");

            entity.HasIndex(e => e.IdAvion, "IX_Mantenimiento_IdAvion");

            entity.Property(e => e.Costo).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Estado)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Responsable)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Tipo)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.IdAvionNavigation).WithMany(p => p.Mantenimientos)
                .HasForeignKey(d => d.IdAvion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Mantenimiento_Aviones");
        });

        modelBuilder.Entity<Pasajero>(entity =>
        {
            entity.HasKey(e => e.IdPasajero).HasName("PK__Pasajero__78E232CBF983321D");

            entity.Property(e => e.Apellido)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Estado).HasDefaultValue(true);
            entity.Property(e => e.Nacionalidad)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Pasaporte)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Telefono)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PuertasEmbarque>(entity =>
        {
            entity.HasKey(e => e.IdPuerta).HasName("PK__PuertasE__4A275A433CDA95D1");

            entity.ToTable("PuertasEmbarque");

            entity.HasIndex(e => e.IdAeropuerto, "IX_PuertasEmbarque_IdAerop");

            entity.HasIndex(e => new { e.IdAeropuerto, e.Numero }, "UQ_Puertas_Aeropuerto_Numero").IsUnique();

            entity.Property(e => e.Estado)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.EstadoAsignacion)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Numero)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Observaciones)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Piso)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Tipo)
                .HasMaxLength(30)
                .IsUnicode(false);

            entity.HasOne(d => d.IdAeropuertoNavigation).WithMany(p => p.PuertasEmbarques)
                .HasForeignKey(d => d.IdAeropuerto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Puertas_Aeropuertos");
        });

        modelBuilder.Entity<Vuelo>(entity =>
        {
            entity.HasKey(e => e.IdVuelo).HasName("PK__Vuelos__21761726F819F17E");

            entity.HasIndex(e => new { e.IdAeropuertoDestino, e.FechaVuelo }, "IX_Vuelos_Destino_Fecha");

            entity.HasIndex(e => new { e.IdAeropuertoOrigen, e.FechaVuelo }, "IX_Vuelos_Origen_Fecha");

            entity.HasIndex(e => e.NumeroVuelo, "UQ__Vuelos__81835A7F349E5519").IsUnique();

            entity.Property(e => e.Estado)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.HoraLlegada).HasPrecision(0);
            entity.Property(e => e.HoraSalida).HasPrecision(0);
            entity.Property(e => e.NumeroVuelo)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Precio).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.IdAeropuertoDestinoNavigation).WithMany(p => p.VueloIdAeropuertoDestinoNavigations)
                .HasForeignKey(d => d.IdAeropuertoDestino)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Vuelos_Aeropuerto_Destino");

            entity.HasOne(d => d.IdAeropuertoOrigenNavigation).WithMany(p => p.VueloIdAeropuertoOrigenNavigations)
                .HasForeignKey(d => d.IdAeropuertoOrigen)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Vuelos_Aeropuerto_Origen");

            entity.HasOne(d => d.IdAvionNavigation).WithMany(p => p.Vuelos)
                .HasForeignKey(d => d.IdAvion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Vuelos_Aviones");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
