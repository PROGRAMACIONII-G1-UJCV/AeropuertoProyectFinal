using AEROPUERTO.SHARED;

namespace Aeropuerto.Cliente.Services
{
    public interface IAerolineaService
    {
        Task<List<AerolineaDto>> Lista();
        Task<AerolineaDto?> Buscar(int id);
        Task<int> Guardar(AerolineaDto dto);
        Task<int> Editar(int id, AerolineaDto dto);
        Task<bool> Eliminar(int id);
    }
}
