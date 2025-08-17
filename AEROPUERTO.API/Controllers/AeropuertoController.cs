using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AEROPUERTO.API.Models;
using AEROPUERTO.SHARED;

namespace AEROPUERTO.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AeropuertoController : ControllerBase
    {
        private readonly DBAeropuertoContext _db;

        public AeropuertoController(DBAeropuertoContext db) => _db = db;

        // GET: api/Aeropuerto/lista
        [HttpGet("lista")]
        public async Task<IActionResult> Lista()
        {
            var rsp = new ResponseApi<List<Models.Aeropuerto>>();
            try
            {
                var lista = await _db.Aeropuertos.AsNoTracking().ToListAsync();
                rsp.EsCorrecto = true;
                rsp.Valor = lista;
            }
            catch (Exception ex)
            {
                rsp.EsCorrecto = false;
                rsp.Mensaje = ex.Message;
            }
            return Ok(rsp);
        }

        // GET: api/Aeropuerto/Buscar/5
        [HttpGet("Buscar/{id:int}")]
        public async Task<IActionResult> Buscar(int id)
        {
            var rsp = new ResponseApi<Models.Aeropuerto>();
            try
            {
                var a = await _db.Aeropuertos.AsNoTracking().FirstOrDefaultAsync(x => x.IdAeropuerto == id);
                if (a is null)
                {
                    rsp.EsCorrecto = false;
                    rsp.Mensaje = "No encontrado";
                    return NotFound(rsp);
                }

                rsp.EsCorrecto = true;
                rsp.Valor = a;
            }
            catch (Exception ex)
            {
                rsp.EsCorrecto = false;
                rsp.Mensaje = ex.Message;
                return BadRequest(rsp);
            }
            return Ok(rsp);
        }

        // POST: api/Aeropuerto/Guardar
        [HttpPost("Guardar")]
        public async Task<IActionResult> Guardar([FromBody] Models.Aeropuerto dto)
        {
            var rsp = new ResponseApi<int>();
            try
            {
                // Normaliza códigos
                dto.CodigoIata = string.IsNullOrWhiteSpace(dto.CodigoIata) ? null : dto.CodigoIata!.ToUpper();
                dto.CodigoIcao = string.IsNullOrWhiteSpace(dto.CodigoIcao) ? null : dto.CodigoIcao!.ToUpper();

                // Validación sencilla de unicidad (además del UNIQUE en BD)
                if (!string.IsNullOrEmpty(dto.CodigoIata) &&
                    await _db.Aeropuertos.AnyAsync(x => x.CodigoIata == dto.CodigoIata))
                {
                    rsp.EsCorrecto = false;
                    rsp.Mensaje = "Código IATA ya existe";
                    return Conflict(rsp);
                }
                if (!string.IsNullOrEmpty(dto.CodigoIcao) &&
                    await _db.Aeropuertos.AnyAsync(x => x.CodigoIcao == dto.CodigoIcao))
                {
                    rsp.EsCorrecto = false;
                    rsp.Mensaje = "Código ICAO ya existe";
                    return Conflict(rsp);
                }

                _db.Aeropuertos.Add(dto);
                await _db.SaveChangesAsync();

                rsp.EsCorrecto = true;
                rsp.Valor = dto.IdAeropuerto;
            }
            catch (DbUpdateException ex)
            {
                rsp.EsCorrecto = false;
                rsp.Mensaje = "Conflicto al guardar (IATA/ICAO únicos). " + ex.Message;
                return Conflict(rsp);
            }
            catch (Exception ex)
            {
                rsp.EsCorrecto = false;
                rsp.Mensaje = ex.Message;
                return BadRequest(rsp);
            }
            return Ok(rsp);
        }

        // PUT: api/Aeropuerto/Editar/5
        [HttpPut("Editar/{id:int}")]
        public async Task<IActionResult> Editar([FromBody] Models.Aeropuerto dto, int id)
        {
            var rsp = new ResponseApi<int>();
            try
            {
                var dbA = await _db.Aeropuertos.FirstOrDefaultAsync(x => x.IdAeropuerto == id);
                if (dbA is null)
                {
                    rsp.EsCorrecto = false;
                    rsp.Mensaje = "Aeropuerto no encontrado";
                    return NotFound(rsp);
                }

                // Normaliza códigos
                var iata = string.IsNullOrWhiteSpace(dto.CodigoIata) ? null : dto.CodigoIata!.ToUpper();
                var icao = string.IsNullOrWhiteSpace(dto.CodigoIcao) ? null : dto.CodigoIcao!.ToUpper();

                // Unicidad excluyendo el registro actual
                if (!string.IsNullOrEmpty(iata) &&
                    await _db.Aeropuertos.AnyAsync(x => x.IdAeropuerto != id && x.CodigoIata == iata))
                {
                    rsp.EsCorrecto = false;
                    rsp.Mensaje = "Código IATA ya existe";
                    return Conflict(rsp);
                }
                if (!string.IsNullOrEmpty(icao) &&
                    await _db.Aeropuertos.AnyAsync(x => x.IdAeropuerto != id && x.CodigoIcao == icao))
                {
                    rsp.EsCorrecto = false;
                    rsp.Mensaje = "Código ICAO ya existe";
                    return Conflict(rsp);
                }

                // Mapeo
                dbA.Nombre = dto.Nombre;
                dbA.Ciudad = dto.Ciudad;
                dbA.Pais = dto.Pais;
                dbA.Direccion = dto.Direccion;
                dbA.Telefono = dto.Telefono;
                dbA.Email = dto.Email;
                dbA.CodigoIata = iata;
                dbA.CodigoIcao = icao;

                await _db.SaveChangesAsync();

                rsp.EsCorrecto = true;
                rsp.Valor = dbA.IdAeropuerto;
            }
            catch (DbUpdateException ex)
            {
                rsp.EsCorrecto = false;
                rsp.Mensaje = "Conflicto al actualizar (IATA/ICAO únicos). " + ex.Message;
                return Conflict(rsp);
            }
            catch (Exception ex)
            {
                rsp.EsCorrecto = false;
                rsp.Mensaje = ex.Message;
                return BadRequest(rsp);
            }
            return Ok(rsp);
        }

        // DELETE: api/Aeropuerto/Eliminar/5
        [HttpDelete("Eliminar/{id:int}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var rsp = new ResponseApi<int>();
            try
            {
                var dbA = await _db.Aeropuertos.FirstOrDefaultAsync(x => x.IdAeropuerto == id);
                if (dbA is null)
                {
                    rsp.EsCorrecto = false;
                    rsp.Mensaje = "Aeropuerto no encontrado";
                    return NotFound(rsp);
                }

                _db.Aeropuertos.Remove(dbA);
                await _db.SaveChangesAsync();

                rsp.EsCorrecto = true;
            }
            catch (Exception ex)
            {
                rsp.EsCorrecto = false;
                rsp.Mensaje = ex.Message;
                return BadRequest(rsp);
            }
            return Ok(rsp);
        }
    }
}
