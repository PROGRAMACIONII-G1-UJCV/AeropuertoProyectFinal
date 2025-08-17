// AEROPUERTO.API/Controllers/VuelosController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AEROPUERTO.API.Models;
using AEROPUERTO.SHARED;

namespace AEROPUERTO.API.Controllers
{
    [Route("api/[controller]")] // api/Vuelos/...
    [ApiController]
    public class VuelosController : ControllerBase
    {
        private readonly DBAeropuertoContext _db;
        public VuelosController(DBAeropuertoContext db) => _db = db;

        // GET: api/Vuelos/lista
        [HttpGet("lista")]
        public async Task<IActionResult> Lista()
        {
            var rsp = new ResponseApi<List<VueloDto>>();
            try
            {
                var data = await _db.Vuelos.AsNoTracking()
                    .Select(v => new VueloDto
                    {
                        IdVuelo = v.IdVuelo,
                        NumeroVuelo = v.NumeroVuelo,
                        IdAeropuertoOrigen = v.IdAeropuertoOrigen,
                        IdAeropuertoDestino = v.IdAeropuertoDestino,
                        IdAvion = v.IdAvion,
                        HoraSalida = v.HoraSalida,
                        HoraLlegada = v.HoraLlegada,
                        FechaVuelo = v.FechaVuelo,           // <— SIN conversión
                        Precio = v.Precio,
                        Estado = v.Estado
                    })
                    .ToListAsync();

                rsp.EsCorrecto = true; rsp.Valor = data;
            }
            catch (Exception ex) { rsp.EsCorrecto = false; rsp.Mensaje = ex.Message; }
            return Ok(rsp);
        }

        // GET: api/Vuelos/buscar/5
        [HttpGet("buscar/{id:int}")]
        public async Task<IActionResult> Buscar(int id)
        {
            var rsp = new ResponseApi<VueloDto>();
            try
            {
                var data = await _db.Vuelos.AsNoTracking()
                    .Where(v => v.IdVuelo == id)
                    .Select(v => new VueloDto
                    {
                        IdVuelo = v.IdVuelo,
                        NumeroVuelo = v.NumeroVuelo,
                        IdAeropuertoOrigen = v.IdAeropuertoOrigen,
                        IdAeropuertoDestino = v.IdAeropuertoDestino,
                        IdAvion = v.IdAvion,
                        HoraSalida = v.HoraSalida,
                        HoraLlegada = v.HoraLlegada,
                        FechaVuelo = v.FechaVuelo,           // <— SIN conversión
                        Precio = v.Precio,
                        Estado = v.Estado
                    })
                    .FirstOrDefaultAsync();

                if (data is null)
                    return NotFound(new ResponseApi<VueloDto> { EsCorrecto = false, Mensaje = "No encontrado" });

                rsp.EsCorrecto = true; rsp.Valor = data;
            }
            catch (Exception ex) { rsp.EsCorrecto = false; rsp.Mensaje = ex.Message; return BadRequest(rsp); }
            return Ok(rsp);
        }

        // POST: api/Vuelos/guardar
        [HttpPost("guardar")]
        public async Task<IActionResult> Guardar([FromBody] VueloDto dto)
        {
            var rsp = new ResponseApi<int>();
            try
            {
                var e = new Vuelo
                {
                    NumeroVuelo = dto.NumeroVuelo,
                    IdAeropuertoOrigen = dto.IdAeropuertoOrigen,
                    IdAeropuertoDestino = dto.IdAeropuertoDestino,
                    IdAvion = dto.IdAvion,
                    HoraSalida = dto.HoraSalida,
                    HoraLlegada = dto.HoraLlegada,
                    FechaVuelo = dto.FechaVuelo,           // <— SIN conversión
                    Precio = dto.Precio,
                    Estado = dto.Estado
                };

                _db.Vuelos.Add(e);
                await _db.SaveChangesAsync();

                rsp.EsCorrecto = true; rsp.Valor = e.IdVuelo;
            }
            catch (Exception ex) { rsp.EsCorrecto = false; rsp.Mensaje = ex.Message; return BadRequest(rsp); }
            return Ok(rsp);
        }

        // PUT: api/Vuelos/editar/5
        [HttpPut("editar/{id:int}")]
        public async Task<IActionResult> Editar([FromBody] VueloDto dto, int id)
        {
            var rsp = new ResponseApi<int>();
            try
            {
                var e = await _db.Vuelos.FirstOrDefaultAsync(x => x.IdVuelo == id);
                if (e is null)
                    return NotFound(new ResponseApi<int> { EsCorrecto = false, Mensaje = "No encontrado" });

                e.NumeroVuelo = dto.NumeroVuelo;
                e.IdAeropuertoOrigen = dto.IdAeropuertoOrigen;
                e.IdAeropuertoDestino = dto.IdAeropuertoDestino;
                e.IdAvion = dto.IdAvion;
                e.HoraSalida = dto.HoraSalida;
                e.HoraLlegada = dto.HoraLlegada;
                e.FechaVuelo = dto.FechaVuelo;             // <— SIN conversión
                e.Precio = dto.Precio;
                e.Estado = dto.Estado;

                _db.Vuelos.Update(e);
                await _db.SaveChangesAsync();

                rsp.EsCorrecto = true; rsp.Valor = e.IdVuelo;
            }
            catch (Exception ex) { rsp.EsCorrecto = false; rsp.Mensaje = ex.Message; return BadRequest(rsp); }
            return Ok(rsp);
        }
    }
}
