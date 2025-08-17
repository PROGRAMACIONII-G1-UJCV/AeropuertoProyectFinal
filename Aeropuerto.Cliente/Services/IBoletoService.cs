using AEROPUERTO.SHARED;

namespace Aeropuerto.Cliente.Services
{
    public interface IBoletoService
    {
        Task<List<BoletoDto>> Lista();
        Task<BoletoDto> Buscar(int id);
        Task<int> Guardar(BoletoDto dto);
        Task<int> Editar(int id, BoletoDto dto);
        Task<bool> Eliminar(int id);

        Task<List<VueloMinDto>> VuelosMin();
        Task<List<PasajeroMinDto>> PasajerosMin();
    }
}
