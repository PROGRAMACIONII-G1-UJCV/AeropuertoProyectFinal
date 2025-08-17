using System.Collections.Generic;  // para List<>
using System.Threading.Tasks;
using AEROPUERTO.SHARED;



namespace Aeropuerto.Cliente.Services
{
    public interface IAeropuertoService
    {
        Task<List<AeropuertoDto>> Lista();
        Task<AeropuertoDto?> Buscar(int id);
        Task<int> Guardar(AeropuertoDto dto);
        Task<int> Editar(int id, AeropuertoDto dto);
        Task<bool> Eliminar(int id);
    }
}