using AEROPUERTO.SHARED;
using System.Net.Http.Json;

namespace Aeropuerto.Cliente.Services
{
    public class PasajeroService : IPasajeroService
    {

        private readonly HttpClient _http;

        public PasajeroService(HttpClient http)
        {
            _http = http;
        }
        public async Task<List<PasajeroDto>> Lista()
        {
            var result = await _http.GetFromJsonAsync<ResponseApi<List<PasajeroDto>>>("api/Pasajero/lista");

            if (result!.EsCorrecto)
                return result.Valor!;
            else
                throw new Exception(result.Mensaje);
        }
        public async Task<PasajeroDto> Buscar(int id)
        {
            var result = await _http.GetFromJsonAsync<ResponseApi<PasajeroDto>>($"api/Pasajero/Buscar/{id}");

            if (result!.EsCorrecto)
                return result.Valor!;
            else
                throw new Exception(result.Mensaje);
        }
        public async Task<int> Guardar(PasajeroDto pasajero)
        {
            var result = await _http.PostAsJsonAsync("api/Pasajero/Guardar", pasajero);
            var response = await result.Content.ReadFromJsonAsync<ResponseApi<int>>();

            if (response!.EsCorrecto)
                return response.Valor!;
            else
                throw new Exception(response.Mensaje);
        }

        public async Task<int> Editar(int id, PasajeroDto pasajero)
        {
            var result = await _http.PutAsJsonAsync($"api/Pasajero/Editar/{pasajero.IdPasajero}", pasajero);
            var response = await result.Content.ReadFromJsonAsync<ResponseApi<int>>();

            if (response!.EsCorrecto)
                return response.Valor!;
            else
                throw new Exception(response.Mensaje);
        }

        public async Task<bool> Eliminar(int id)
        {
            var result = await _http.DeleteAsync($"api/Pasajero/Eliminar/{id}");
            var response = await result.Content.ReadFromJsonAsync<ResponseApi<int>>();

            if (response!.EsCorrecto)
                return response.EsCorrecto!;
            else
                throw new Exception(response.Mensaje);
        }

       
    }

   
}
