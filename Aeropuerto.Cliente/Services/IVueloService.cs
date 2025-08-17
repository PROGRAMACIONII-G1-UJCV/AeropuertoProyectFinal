// Aeropuerto.Cliente/Services/IVueloService.cs
using AEROPUERTO.SHARED;

namespace Aeropuerto.Cliente.Services
{
    public interface IVueloService
    {
        Task<List<VueloDto>> Lista();
        Task<VueloDto> Buscar(int id);
        Task<int> Guardar(VueloDto dto);
        Task<int> Editar(int id, VueloDto dto);
        Task<bool> Eliminar(int id);
    }
}
