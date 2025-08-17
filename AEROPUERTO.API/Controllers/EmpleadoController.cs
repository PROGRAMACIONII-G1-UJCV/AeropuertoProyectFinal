using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AEROPUERTO.API.Models;
using AEROPUERTO.SHARED;

namespace AEROPUERTO.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmpleadoController : ControllerBase
    {
        private readonly DBAeropuertoContext _db;

        public EmpleadoController(DBAeropuertoContext db)
        {
            _db = db;
        }

        // GET: api/Empleado/lista
        [HttpGet("lista")]
        public async Task<IActionResult> Lista()
        {
            var rsp = new ResponseApi<List<EmpleadoDto>>();

            try
            {
                var data = await (from e in _db.Empleados.AsNoTracking()
                                  join a in _db.Aeropuertos.AsNoTracking()
                                      on e.IdAeropuerto equals a.IdAeropuerto
                                  select new EmpleadoDto
                                  {
                                      IdEmpleado = e.IdEmpleado,
                                      Nombre = e.Nombre,
                                      Apellido = e.Apellido,
                                      Edad = e.Edad,
                                      Cargo = e.Cargo,
                                      IdAeropuerto = e.IdAeropuerto,
                                      AeropuertoNombre = a.Nombre,
                                      FechaIngreso = e.FechaIngreso.ToDateTime(TimeOnly.MinValue), // DateOnly → DateTime
                                      Email = e.Email,
                                      Telefono = e.Telefono,
                                      Estado = e.Estado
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

        // GET: api/Empleado/Buscar/5
        [HttpGet("Buscar/{id:int}")]
        public async Task<IActionResult> Buscar(int id)
        {
            var rsp = new ResponseApi<EmpleadoDto>();

            try
            {
                var data = await (from e in _db.Empleados.AsNoTracking()
                                  where e.IdEmpleado == id
                                  join a in _db.Aeropuertos.AsNoTracking()
                                      on e.IdAeropuerto equals a.IdAeropuerto
                                  select new EmpleadoDto
                                  {
                                      IdEmpleado = e.IdEmpleado,
                                      Nombre = e.Nombre,
                                      Apellido = e.Apellido,
                                      Edad = e.Edad,
                                      Cargo = e.Cargo,
                                      IdAeropuerto = e.IdAeropuerto,
                                      AeropuertoNombre = a.Nombre,
                                      FechaIngreso = e.FechaIngreso.ToDateTime(TimeOnly.MinValue),
                                      Email = e.Email,
                                      Telefono = e.Telefono,
                                      Estado = e.Estado
                                  }).FirstOrDefaultAsync();

                if (data == null)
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

        // POST: api/Empleado/Guardar
        [HttpPost("Guardar")]
        public async Task<IActionResult> Guardar([FromBody] EmpleadoDto dto)
        {
            var rsp = new ResponseApi<int>();

            try
            {
                var e = new Models.Empleado
                {
                    Nombre = dto.Nombre,
                    Apellido = dto.Apellido,
                    Edad = dto.Edad,
                    Cargo = dto.Cargo,
                    IdAeropuerto = dto.IdAeropuerto,
                    FechaIngreso = DateOnly.FromDateTime(dto.FechaIngreso), // DateTime → DateOnly
                    Email = dto.Email,
                    Telefono = dto.Telefono,
                    Estado = dto.Estado
                };

                _db.Empleados.Add(e);
                await _db.SaveChangesAsync();

                rsp.EsCorrecto = true;
                rsp.Valor = e.IdEmpleado;
            }
            catch (Exception ex)
            {
                rsp.EsCorrecto = false;
                rsp.Mensaje = ex.Message;
                return BadRequest(rsp);
            }

            return Ok(rsp);
        }

        // PUT: api/Empleado/Editar/5
        [HttpPut("Editar/{id:int}")]
        public async Task<IActionResult> Editar(int id, [FromBody] EmpleadoDto dto)
        {
            var rsp = new ResponseApi<int>();

            try
            {
                var e = await _db.Empleados.FindAsync(id);

                if (e == null)
                {
                    rsp.EsCorrecto = false;
                    rsp.Mensaje = "No encontrado";
                    return NotFound(rsp);
                }

                e.Nombre = dto.Nombre;
                e.Apellido = dto.Apellido;
                e.Edad = dto.Edad;
                e.Cargo = dto.Cargo;
                e.IdAeropuerto = dto.IdAeropuerto;
                e.FechaIngreso = DateOnly.FromDateTime(dto.FechaIngreso); // DateTime → DateOnly
                e.Email = dto.Email;
                e.Telefono = dto.Telefono;
                e.Estado = dto.Estado;

                await _db.SaveChangesAsync();

                rsp.EsCorrecto = true;
                rsp.Valor = e.IdEmpleado;
            }
            catch (Exception ex)
            {
                rsp.EsCorrecto = false;
                rsp.Mensaje = ex.Message;
                return BadRequest(rsp);
            }

            return Ok(rsp);
        }

        // DELETE: api/Empleado/Eliminar/5
        [HttpDelete("Eliminar/{id:int}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var rsp = new ResponseApi<int>();

            try
            {
                var e = await _db.Empleados.FindAsync(id);

                if (e == null)
                {
                    rsp.EsCorrecto = false;
                    rsp.Mensaje = "No encontrado";
                    return NotFound(rsp);
                }

                _db.Empleados.Remove(e);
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
