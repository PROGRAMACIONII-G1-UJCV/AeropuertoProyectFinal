using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AEROPUERTO.API.Models;
using AEROPUERTO.SHARED;

namespace AEROPUERTO.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AerolineaController : ControllerBase
    {
        private readonly DBAeropuertoContext _db;
        public AerolineaController(DBAeropuertoContext db) => _db = db;

        [HttpGet("lista")]
        public async Task<IActionResult> Lista()
        {
            var rsp = new ResponseApi<List<Models.Aerolinea>>();
            try
            {
                rsp.EsCorrecto = true;
                rsp.Valor = await _db.Aerolineas.AsNoTracking().ToListAsync();
            }
            catch (Exception ex) { rsp.EsCorrecto = false; rsp.Mensaje = ex.Message; }
            return Ok(rsp);
        }

        [HttpGet("Buscar/{id:int}")]
        public async Task<IActionResult> Buscar(int id)
        {
            var rsp = new ResponseApi<Models.Aerolinea>();
            try
            {
                var a = await _db.Aerolineas.AsNoTracking().FirstOrDefaultAsync(x => x.IdAerolinea == id);
                if (a is null) { rsp.EsCorrecto = false; rsp.Mensaje = "No encontrado"; return NotFound(rsp); }
                rsp.EsCorrecto = true; rsp.Valor = a;
            }
            catch (Exception ex) { rsp.EsCorrecto = false; rsp.Mensaje = ex.Message; return BadRequest(rsp); }
            return Ok(rsp);
        }

        [HttpPost("Guardar")]
        public async Task<IActionResult> Guardar([FromBody] Models.Aerolinea dto)
        {
            var rsp = new ResponseApi<int>();
            try
            {
                dto.Email = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email!.Trim();
                dto.SitioWeb = string.IsNullOrWhiteSpace(dto.SitioWeb) ? null : dto.SitioWeb!.Trim();

                _db.Aerolineas.Add(dto);
                await _db.SaveChangesAsync();

                rsp.EsCorrecto = true; rsp.Valor = dto.IdAerolinea;
            }
            catch (Exception ex) { rsp.EsCorrecto = false; rsp.Mensaje = ex.Message; return BadRequest(rsp); }
            return Ok(rsp);
        }

        [HttpPut("Editar/{id:int}")]
        public async Task<IActionResult> Editar([FromBody] Models.Aerolinea dto, int id)
        {
            var rsp = new ResponseApi<int>();
            try
            {
                var dbA = await _db.Aerolineas.FirstOrDefaultAsync(x => x.IdAerolinea == id);
                if (dbA is null) { rsp.EsCorrecto = false; rsp.Mensaje = "No encontrado"; return NotFound(rsp); }

                dbA.Nombre = dto.Nombre;
                dbA.PaisOrigen = dto.PaisOrigen;
                dbA.AñoFundacion = dto.AñoFundacion;
                dbA.SitioWeb = string.IsNullOrWhiteSpace(dto.SitioWeb) ? null : dto.SitioWeb!.Trim();
                dbA.Telefono = dto.Telefono;
                dbA.Email = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email!.Trim();
                dbA.Direccion = dto.Direccion;
                dbA.Estado = dto.Estado;

                await _db.SaveChangesAsync();
                rsp.EsCorrecto = true; rsp.Valor = dbA.IdAerolinea;
            }
            catch (Exception ex) { rsp.EsCorrecto = false; rsp.Mensaje = ex.Message; return BadRequest(rsp); }
            return Ok(rsp);
        }

        [HttpDelete("Eliminar/{id:int}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var rsp = new ResponseApi<int>();
            try
            {
                var dbA = await _db.Aerolineas.FirstOrDefaultAsync(x => x.IdAerolinea == id);
                if (dbA is null) { rsp.EsCorrecto = false; rsp.Mensaje = "No encontrado"; return NotFound(rsp); }

                _db.Aerolineas.Remove(dbA);
                await _db.SaveChangesAsync();

                rsp.EsCorrecto = true;
            }
            catch (Exception ex) { rsp.EsCorrecto = false; rsp.Mensaje = ex.Message; return BadRequest(rsp); }
            return Ok(rsp);
        }
    }
}
