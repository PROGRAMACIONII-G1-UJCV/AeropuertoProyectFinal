using AEROPUERTO.SHARED;

namespace Aeropuerto.Cliente.Services
{
    public interface IEmpleadoService
    {
        Task<List<EmpleadoDto>> Lista();
        Task<EmpleadoDto?> Buscar(int id);
        Task<int> Guardar(EmpleadoDto dto);
        Task<int> Editar(int id, EmpleadoDto dto);
        Task<bool> Eliminar(int id);
    }
}
