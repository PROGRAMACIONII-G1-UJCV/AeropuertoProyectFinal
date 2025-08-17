using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AEROPUERTO.API.Models;
using AEROPUERTO.SHARED;

namespace AEROPUERTO.API.Controllers
{
    [Route("api/[controller]")]   // => api/Boletos/...
    [ApiController]
    public class BoletosController : ControllerBase
    {
        private readonly DBAeropuertoContext _db;
        public BoletosController(DBAeropuertoContext db) => _db = db;

        // GET: api/Boletos/lista
        [HttpGet("lista")]
        public async Task<IActionResult> Lista()
        {
            var rsp = new ResponseApi<List<BoletoDto>>();
            try
            {
                var data = await (from b in _db.Boletos.AsNoTracking()
                                  join v in _db.Vuelos.AsNoTracking()
                                        on b.IdVuelo equals v.IdVuelo
                                  join p in _db.Pasajeros.AsNoTracking()
                                        on b.IdPasajero equals p.IdPasajero
                                  select new BoletoDto
                                  {
                                      IdBoleto = b.IdBoleto,
                                      IdVuelo = b.IdVuelo,
                                      IdPasajero = b.IdPasajero,
                                      Asiento = b.Asiento,
                                      Precio = b.Precio,
                                      FechaCompra = b.FechaCompra,
                                      Estado = b.Estado,
                                      FormaPago = b.FormaPago,
                                      CodigoReserva = b.CodigoReserva,
                                      NumeroVuelo = v.NumeroVuelo,
                                      PasajeroNombre = p.Nombre + " " + p.Apellido
                                  }).ToListAsync();

                rsp.EsCorrecto = true;
                rsp.Valor = data;
            }
            catch (Exception ex) { rsp.EsCorrecto = false; rsp.Mensaje = ex.Message; }

            return Ok(rsp);
        }

        // GET: api/Boletos/buscar/5
        [HttpGet("buscar/{id:int}")]
        public async Task<IActionResult> Buscar(int id)
        {
            var rsp = new ResponseApi<BoletoDto>();
            try
            {
                var data = await (from b in _db.Boletos.AsNoTracking()
                                  where b.IdBoleto == id
                                  join v in _db.Vuelos.AsNoTracking()
                                        on b.IdVuelo equals v.IdVuelo
                                  join p in _db.Pasajeros.AsNoTracking()
                                        on b.IdPasajero equals p.IdPasajero
                                  select new BoletoDto
                                  {
                                      IdBoleto = b.IdBoleto,
                                      IdVuelo = b.IdVuelo,
                                      IdPasajero = b.IdPasajero,
                                      Asiento = b.Asiento,
                                      Precio = b.Precio,
                                      FechaCompra = b.FechaCompra,
                                      Estado = b.Estado,
                                      FormaPago = b.FormaPago,
                                      CodigoReserva = b.CodigoReserva,
                                      NumeroVuelo = v.NumeroVuelo,
                                      PasajeroNombre = p.Nombre + " " + p.Apellido
                                  }).FirstOrDefaultAsync();

                if (data is null) { rsp.EsCorrecto = false; rsp.Mensaje = "No encontrado"; return NotFound(rsp); }

                rsp.EsCorrecto = true; rsp.Valor = data;
            }
            catch (Exception ex) { rsp.EsCorrecto = false; rsp.Mensaje = ex.Message; return BadRequest(rsp); }

            return Ok(rsp);
        }
        [HttpPost("guardar")]
        public async Task<IActionResult> Guardar([FromBody] BoletoDto dto)
        {
            var rsp = new ResponseApi<int>();
            try
            {
                // Validaciones previas
                if (dto.IdVuelo <= 0) return BadRequest(new ResponseApi<int> { EsCorrecto = false, Mensaje = "Debes seleccionar un vuelo." });
                if (dto.IdPasajero <= 0) return BadRequest(new ResponseApi<int> { EsCorrecto = false, Mensaje = "Debes seleccionar un pasajero." });
                if (string.IsNullOrWhiteSpace(dto.Asiento)) return BadRequest(new ResponseApi<int> { EsCorrecto = false, Mensaje = "El asiento es obligatorio." });
                if (string.IsNullOrWhiteSpace(dto.Estado)) return BadRequest(new ResponseApi<int> { EsCorrecto = false, Mensaje = "El estado es obligatorio." });
                if (string.IsNullOrWhiteSpace(dto.FormaPago)) return BadRequest(new ResponseApi<int> { EsCorrecto = false, Mensaje = "La forma de pago es obligatoria." });

                // FKs existen
                if (!await _db.Vuelos.AnyAsync(v => v.IdVuelo == dto.IdVuelo))
                    return BadRequest(new ResponseApi<int> { EsCorrecto = false, Mensaje = "El vuelo seleccionado no existe." });

                if (!await _db.Pasajeros.AnyAsync(p => p.IdPasajero == dto.IdPasajero))
                    return BadRequest(new ResponseApi<int> { EsCorrecto = false, Mensaje = "El pasajero seleccionado no existe." });

                // Unicidad: asiento por vuelo
                var asientoOcupado = await _db.Boletos.AnyAsync(b => b.IdVuelo == dto.IdVuelo && b.Asiento == dto.Asiento);
                if (asientoOcupado)
                    return BadRequest(new ResponseApi<int> { EsCorrecto = false, Mensaje = $"El asiento {dto.Asiento} ya está ocupado en ese vuelo." });

                var e = new Boleto
                {
                    IdVuelo = dto.IdVuelo,
                    IdPasajero = dto.IdPasajero,
                    Asiento = dto.Asiento,
                    Precio = dto.Precio,
                    FechaCompra = dto.FechaCompra,
                    Estado = dto.Estado,
                    FormaPago = dto.FormaPago,
                    CodigoReserva = string.IsNullOrWhiteSpace(dto.CodigoReserva)
                                    ? Guid.NewGuid().ToString("N")[..10].ToUpper()
                                    : dto.CodigoReserva
                };

                _db.Boletos.Add(e);
                await _db.SaveChangesAsync();

                rsp.EsCorrecto = true;
                rsp.Valor = e.IdBoleto;
                return Ok(rsp);
            }
            catch (DbUpdateException ex)
            {
                rsp.EsCorrecto = false;
                rsp.Mensaje = ex.InnerException?.Message ?? ex.Message;
                return BadRequest(rsp);
            }
            catch (Exception ex)
            {
                rsp.EsCorrecto = false;
                rsp.Mensaje = ex.Message;
                return BadRequest(rsp);
            }
        }

        [HttpPut("editar/{id:int}")]
        public async Task<IActionResult> Editar([FromBody] BoletoDto dto, int id)
        {
            var rsp = new ResponseApi<int>();
            try
            {
                var e = await _db.Boletos.FirstOrDefaultAsync(x => x.IdBoleto == id);
                if (e is null)
                    return NotFound(new ResponseApi<int> { EsCorrecto = false, Mensaje = "No encontrado" });

                if (dto.IdVuelo <= 0 || dto.IdPasajero <= 0)
                    return BadRequest(new ResponseApi<int> { EsCorrecto = false, Mensaje = "Vuelo y pasajero son obligatorios." });

                // Unicidad de asiento si lo cambian
                var asientoOcupado = await _db.Boletos.AnyAsync(b => b.IdVuelo == dto.IdVuelo && b.Asiento == dto.Asiento && b.IdBoleto != id);
                if (asientoOcupado)
                    return BadRequest(new ResponseApi<int> { EsCorrecto = false, Mensaje = $"El asiento {dto.Asiento} ya está ocupado en ese vuelo." });

                e.IdVuelo = dto.IdVuelo;
                e.IdPasajero = dto.IdPasajero;
                e.Asiento = dto.Asiento;
                e.Precio = dto.Precio;
                e.FechaCompra = dto.FechaCompra;
                e.Estado = dto.Estado;
                e.FormaPago = dto.FormaPago;
                e.CodigoReserva = string.IsNullOrWhiteSpace(dto.CodigoReserva)
                                  ? e.CodigoReserva
                                  : dto.CodigoReserva;

                _db.Boletos.Update(e);
                await _db.SaveChangesAsync();

                rsp.EsCorrecto = true;
                rsp.Valor = e.IdBoleto;
                return Ok(rsp);
            }
            catch (DbUpdateException ex)
            {
                rsp.EsCorrecto = false;
                rsp.Mensaje = ex.InnerException?.Message ?? ex.Message;
                return BadRequest(rsp);
            }
            catch (Exception ex)
            {
                rsp.EsCorrecto = false;
                rsp.Mensaje = ex.Message;
                return BadRequest(rsp);
            }
        }

        // DELETE: api/Boletos/eliminar/5
        [HttpDelete("eliminar/{id:int}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var rsp = new ResponseApi<int>();
            try
            {
                var e = await _db.Boletos.FirstOrDefaultAsync(x => x.IdBoleto == id);
                if (e is null) { rsp.EsCorrecto = false; rsp.Mensaje = "No encontrado"; return NotFound(rsp); }

                _db.Boletos.Remove(e);
                await _db.SaveChangesAsync();

                rsp.EsCorrecto = true;
            }
            catch (Exception ex) { rsp.EsCorrecto = false; rsp.Mensaje = ex.Message; return BadRequest(rsp); }

            return Ok(rsp);
        }

        // --------- Endpoints pequeños para combos ---------

        // GET: api/Boletos/vuelos-min  (Id, Numero)
        [HttpGet("vuelos-min")]
        public async Task<IActionResult> VuelosMin()
        {
            var rsp = new ResponseApi<List<VueloMinDto>>();
            try
            {
                var data = await _db.Vuelos
                    .AsNoTracking()
                    .Select(v => new VueloMinDto { IdVuelo = v.IdVuelo, NumeroVuelo = v.NumeroVuelo })
                    .OrderBy(x => x.NumeroVuelo)
                    .ToListAsync();

                rsp.EsCorrecto = true;
                rsp.Valor = data;
            }
            catch (Exception ex) { rsp.EsCorrecto = false; rsp.Mensaje = ex.Message; }
            return Ok(rsp);
        }

        // GET: api/Boletos/pasajeros-min  (Id, NombreCompleto)
        [HttpGet("pasajeros-min")]
        public async Task<IActionResult> PasajerosMin()
        {
            var rsp = new ResponseApi<List<PasajeroMinDto>>();
            try
            {
                var data = await _db.Pasajeros
                    .AsNoTracking()
                    .Select(p => new PasajeroMinDto
                    {
                        IdPasajero = p.IdPasajero,
                        NombreCompleto = p.Nombre + " " + p.Apellido
                    })
                    .OrderBy(x => x.NombreCompleto)
                    .ToListAsync();

                rsp.EsCorrecto = true;
                rsp.Valor = data;
            }
            catch (Exception ex) { rsp.EsCorrecto = false; rsp.Mensaje = ex.Message; }
            return Ok(rsp);
        }
    }
}
