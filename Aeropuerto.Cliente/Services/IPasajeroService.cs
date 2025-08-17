using AEROPUERTO.SHARED;
namespace Aeropuerto.Cliente.Services
{
    public interface IPasajeroService
    {
        Task<List<PasajeroDto>> Lista();
        Task<PasajeroDto> Buscar(int id);
        Task<int> Guardar(PasajeroDto pasajero);
        Task<int> Editar(int id, PasajeroDto pasajero);
        Task<bool> Eliminar(int id);


    }
}



