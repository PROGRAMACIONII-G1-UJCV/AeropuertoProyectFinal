using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AEROPUERTO.API.Models;
using AEROPUERTO.SHARED;

namespace AEROPUERTO.API.Controllers
{
    [Route("api/[controller]")]         
    [ApiController]
    public class AvionesController : ControllerBase
    {
        private readonly DBAeropuertoContext _db;
        public AvionesController(DBAeropuertoContext db) => _db = db;

        // GET: api/Aviones/lista
        [HttpGet("lista")]
        public async Task<IActionResult> Lista()
        {
            var rsp = new ResponseApi<List<AvionDto>>();
            try
            {
                var data = await (from v in _db.Aviones.AsNoTracking()
                                  join a in _db.Aerolineas.AsNoTracking()
                                        on v.IdAerolinea equals a.IdAerolinea
                                  select new AvionDto
                                  {
                                      IdAvion = v.IdAvion,
                                      Matricula = v.Matricula,
                                      Modelo = v.Modelo,
                                      Capacidad = v.Capacidad,
                                      AnioFabricacion = v.AnioFabricacion, // ojo: sin ñ
                                      IdAerolinea = v.IdAerolinea,
                                      AerolineaNombre = a.Nombre,
                                      Estado = v.Estado,
                                      Tipo = v.Tipo,
                                      UltimoMantenimiento = v.UltimoMantenimiento.HasValue
                                    ? v.UltimoMantenimiento.Value.ToDateTime(TimeOnly.MinValue)
                                    : (DateTime?)null
                                  }).ToListAsync();

                rsp.EsCorrecto = true;
                rsp.Valor = data;
            }
            catch (Exception ex)
            {
                rsp.EsCorrecto = false;
                rsp.Mensaje = ex.Message;
            }

            return Ok(rsp);
        }

        // GET: api/Aviones/buscar/5
        [HttpGet("buscar/{id:int}")]
        public async Task<IActionResult> Buscar(int id)
        {
            var rsp = new ResponseApi<AvionDto>();
            try
            {
                var data = await (from v in _db.Aviones.AsNoTracking()
                                  where v.IdAvion == id
                                  join a in _db.Aerolineas.AsNoTracking()
                                        on v.IdAerolinea equals a.IdAerolinea
                                  select new AvionDto
                                  {
                                      IdAvion = v.IdAvion,
                                      Matricula = v.Matricula,
                                      Modelo = v.Modelo,
                                      Capacidad = v.Capacidad,
                                      AnioFabricacion = v.AnioFabricacion,
                                      IdAerolinea = v.IdAerolinea,
                                      AerolineaNombre = a.Nombre,
                                      Estado = v.Estado,
                                      Tipo = v.Tipo,
                                      UltimoMantenimiento = v.UltimoMantenimiento.HasValue
                                          ? v.UltimoMantenimiento.Value.ToDateTime(TimeOnly.MinValue)
                                          : (DateTime?)null
                                  }).FirstOrDefaultAsync();

                if (data is null)
                {
                    rsp.EsCorrecto = false;
                    rsp.Mensaje = "No encontrado";
                    return NotFound(rsp);
                }

                rsp.EsCorrecto = true;
                rsp.Valor = data;
            }
            catch (Exception ex)
            {
                rsp.EsCorrecto = false;
                rsp.Mensaje = ex.Message;
                return BadRequest(rsp);
            }

            return Ok(rsp);
        }

        // POST: api/Aviones/guardar
        [HttpPost("guardar")]
        public async Task<IActionResult> Guardar([FromBody] AvionDto dto)
        {
            var rsp = new ResponseApi<int>();
            try
            {
                var e = new Aviones
                {
                    Matricula = dto.Matricula,
                    Modelo = dto.Modelo,
                    Capacidad = dto.Capacidad,
                    AnioFabricacion = dto.AnioFabricacion,
                    IdAerolinea = dto.IdAerolinea,
                    Estado = dto.Estado,
                    Tipo = dto.Tipo,
                    UltimoMantenimiento = dto.UltimoMantenimiento.HasValue
                        ? DateOnly.FromDateTime(dto.UltimoMantenimiento.Value)
                        : (DateOnly?)null
                };

                _db.Aviones.Add(e);
                await _db.SaveChangesAsync();

                rsp.EsCorrecto = true;
                rsp.Valor = e.IdAvion;
            }
            catch (Exception ex)
            {
                rsp.EsCorrecto = false;
                rsp.Mensaje = ex.Message;
                return BadRequest(rsp);
            }

            return Ok(rsp);
        }

        // PUT: api/Aviones/editar/5
        [HttpPut("editar/{id:int}")]
        public async Task<IActionResult> Editar([FromBody] AvionDto dto, int id)
        {
            var rsp = new ResponseApi<int>();
            try
            {
                var e = await _db.Aviones.FirstOrDefaultAsync(x => x.IdAvion == id);
                if (e is null)
                {
                    rsp.EsCorrecto = false;
                    rsp.Mensaje = "No encontrado";
                    return NotFound(rsp);
                }

                e.Matricula = dto.Matricula;
                e.Modelo = dto.Modelo;
                e.Capacidad = dto.Capacidad;
                e.AnioFabricacion = dto.AnioFabricacion;
                e.IdAerolinea = dto.IdAerolinea;
                e.Estado = dto.Estado;
                e.Tipo = dto.Tipo;
                e.UltimoMantenimiento = dto.UltimoMantenimiento.HasValue
                    ? DateOnly.FromDateTime(dto.UltimoMantenimiento.Value)
                    : (DateOnly?)null;

                _db.Aviones.Update(e);
                await _db.SaveChangesAsync();

                rsp.EsCorrecto = true;
                rsp.Valor = e.IdAvion;
            }
            catch (Exception ex)
            {
                rsp.EsCorrecto = false;
                rsp.Mensaje = ex.Message;
                return BadRequest(rsp);
            }

            return Ok(rsp);
        }

        // DELETE: api/Aviones/eliminar/5
        [HttpDelete("eliminar/{id:int}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var rsp = new ResponseApi<int>();
            try
            {
                var e = await _db.Aviones.FirstOrDefaultAsync(x => x.IdAvion == id);
                if (e is null)
                {
                    rsp.EsCorrecto = false;
                    rsp.Mensaje = "No encontrado";
                    return NotFound(rsp);
                }

                _db.Aviones.Remove(e);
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
