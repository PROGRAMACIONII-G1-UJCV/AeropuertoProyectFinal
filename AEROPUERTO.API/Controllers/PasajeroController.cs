using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using AEROPUERTO.API.Models;
using AEROPUERTO.SHARED;
using Microsoft.EntityFrameworkCore;


namespace AEROPUERTO.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PasajeroController : ControllerBase
    {

        //SERVICIO DE LA BASE DE DATOS

        private readonly DBAeropuertoContext _dbContext;

        public PasajeroController(DBAeropuertoContext dbContext)
        {
            _dbContext = dbContext;
        }

        //METODO QUE MUESTRA LA LISTA DE AEROPUERTOS

        [HttpGet]
        [Route("lista")]
        public async Task<IActionResult> Lista()
        {
            var responseApi = new ResponseApi<List<Models.Pasajero>>();

            var listaPasajero = new List<Models.Pasajero>();
            try
            {
                foreach (var item in await _dbContext.Pasajeros.ToListAsync())

                {

                    listaPasajero.Add(new Models.Pasajero
                    {
                        IdPasajero = item.IdPasajero,
                        Nombre = item.Nombre,
                        Apellido = item.Apellido,
                        Pasaporte = item.Pasaporte,
                        Nacionalidad = item.Nacionalidad,
                        Email = item.Email,
                        Telefono = item.Telefono,
                        FechaNacimiento = item.FechaNacimiento,
                        Estado = item.Estado



                    });

                }


                responseApi.EsCorrecto = true;
                responseApi.Valor = listaPasajero;

            }
            catch (Exception ex)
            {

                responseApi.EsCorrecto = false;
                responseApi.Mensaje = ex.Message;

            }

            return Ok(responseApi);
        }

        //METODO PARA BUSCAR UN PASAJERO


        [HttpGet]
        [Route("Buscar/{id}")]
        public async Task<IActionResult> Buscar(int id)
        {
            var responseApi = new ResponseApi<Pasajero>();
            var Pasajero = new Pasajero();

            try
            {
                var dbPasajero = await _dbContext.Pasajeros.FirstOrDefaultAsync(x => x.IdPasajero == id);

                if (dbPasajero != null)
                {
                 
                    Pasajero.IdPasajero = dbPasajero.IdPasajero;
                    Pasajero.Nombre = dbPasajero.Nombre;
                    Pasajero.Apellido = dbPasajero.Apellido;
                    Pasajero.Pasaporte = dbPasajero.Pasaporte;
                    Pasajero.Nacionalidad = dbPasajero.Nacionalidad;
                    Pasajero.Email = dbPasajero.Email;
                    Pasajero.Telefono = dbPasajero.Telefono;
                    Pasajero.FechaNacimiento = dbPasajero.FechaNacimiento;
                    Pasajero.Estado = dbPasajero.Estado;

                    responseApi.EsCorrecto = true;
                    responseApi.Valor = Pasajero;
                }
                else
                {
                    responseApi.EsCorrecto = false;
                    responseApi.Mensaje = "No encontrado";
                }

            }
            catch (Exception ex)
            {

                responseApi.EsCorrecto = false;
                responseApi.Mensaje = ex.Message;
            }

            return Ok(responseApi);
        }

        //METODO AGREGAR PASAJERO

        [HttpPost]
        [Route("Guardar")]
        public async Task<IActionResult> Guardar([FromBody] Pasajero pasajero)
        {
            var responseApi = new ResponseApi<int>();

            try
            {
                var dbPasajero = new Pasajero
                {
                    Nombre = pasajero.Nombre,
                    Apellido = pasajero.Apellido,
                    Pasaporte = pasajero.Pasaporte,
                    Nacionalidad = pasajero.Nacionalidad,
                    Email = pasajero.Email,
                    Telefono = pasajero.Telefono,
                    FechaNacimiento = pasajero.FechaNacimiento,
                    Estado = pasajero.Estado
                };

                _dbContext.Pasajeros.Add(dbPasajero);
                await _dbContext.SaveChangesAsync();

                if (dbPasajero.IdPasajero != 0)
                {
                    responseApi.EsCorrecto = true;
                    responseApi.Valor = dbPasajero.IdPasajero;
                }
                else
                {
                    responseApi.EsCorrecto = false;
                    responseApi.Mensaje = "No guardado";
                }
            }
            catch (Exception ex)
            {
                responseApi.EsCorrecto = false;
                responseApi.Mensaje = ex.Message;
                return BadRequest(responseApi);
            }

            return Ok(responseApi);
        }

        //METODO EDITAR PASAJERO

        [HttpPut]
        [Route("Editar/{id:int}")]
        public async Task<IActionResult> Editar([FromBody] Pasajero pasajero, int id)
        {
            var responseApi = new ResponseApi<int>();

            try
            {
                var dbPasajero = await _dbContext.Pasajeros
                    .FirstOrDefaultAsync(p => p.IdPasajero == id);

                if (dbPasajero != null)
                {
                    dbPasajero.Nombre = pasajero.Nombre;
                    dbPasajero.Apellido = pasajero.Apellido;
                    dbPasajero.Pasaporte = pasajero.Pasaporte;
                    dbPasajero.Nacionalidad = pasajero.Nacionalidad;
                    dbPasajero.Email = pasajero.Email;
                    dbPasajero.Telefono = pasajero.Telefono;
                    dbPasajero.FechaNacimiento = pasajero.FechaNacimiento; // DateOnly
                    dbPasajero.Estado = pasajero.Estado;

                    _dbContext.Pasajeros.Update(dbPasajero);
                    await _dbContext.SaveChangesAsync();

                    responseApi.EsCorrecto = true;
                    responseApi.Valor = dbPasajero.IdPasajero;
                }
                else
                {
                    responseApi.EsCorrecto = false;
                    responseApi.Mensaje = "Pasajero no encontrado";
                }
            }
            catch (Exception ex)
            {
                responseApi.EsCorrecto = false;
                responseApi.Mensaje = ex.Message;
                return BadRequest(responseApi);
            }

            return Ok(responseApi);
        }



        //METODO ELIMINAR PASAJERO
        [HttpDelete]
        [Route("Eliminar/{id:int}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var responseApi = new ResponseApi<int>();

            try
            {
                var dbPasajero = await _dbContext.Pasajeros.FirstOrDefaultAsync(p => p.IdPasajero == id);

                if (dbPasajero != null)
                {
                    _dbContext.Pasajeros.Remove(dbPasajero);
                    await _dbContext.SaveChangesAsync();

                    responseApi.EsCorrecto = true;
                }
                else
                {
                    responseApi.EsCorrecto = false;
                    responseApi.Mensaje = "Pasajero no encontrado";
                }
            }
            catch (Exception ex)
            {
                responseApi.EsCorrecto = false;
                responseApi.Mensaje = ex.Message;
                return BadRequest(responseApi);
            }

            return Ok(responseApi);
        }































































    }
}
