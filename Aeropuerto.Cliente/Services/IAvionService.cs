using AEROPUERTO.SHARED;

namespace Aeropuerto.Cliente.Services
{
    public interface IAvionService
    {
        Task<List<AvionDto>> Lista();
        Task<AvionDto> Buscar(int id);
        Task<int> Guardar(AvionDto dto);
        Task<int> Editar(int id, AvionDto dto);
        Task<bool> Eliminar(int id);
    }
}
