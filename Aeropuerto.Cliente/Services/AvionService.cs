using System.Net.Http.Json;
using AEROPUERTO.SHARED;

namespace Aeropuerto.Cliente.Services
{
    public class AvionService : IAvionService
    {
        private readonly HttpClient _http;

        public AvionService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<AvionDto>> Lista()
        {
            var resp = await _http.GetFromJsonAsync<ResponseApi<List<AvionDto>>>("api/Aviones/lista");
            if (resp is { EsCorrecto: true } && resp.Valor is not null)
                return resp.Valor;

            throw new Exception(resp?.Mensaje ?? "No se pudo obtener la lista de aviones.");
        }

        public async Task<AvionDto> Buscar(int id)
        {
            var resp = await _http.GetFromJsonAsync<ResponseApi<AvionDto>>($"api/Aviones/buscar/{id}");
            if (resp is { EsCorrecto: true } && resp.Valor is not null)
                return resp.Valor;

            throw new Exception(resp?.Mensaje ?? "No se pudo obtener el avión.");
        }

        public async Task<int> Guardar(AvionDto dto)
        {
            var httpResp = await _http.PostAsJsonAsync("api/Aviones/guardar", dto);
            var resp = await httpResp.Content.ReadFromJsonAsync<ResponseApi<int>>();

            if (resp is { EsCorrecto: true })
                return resp!.Valor;

            throw new Exception(resp?.Mensaje ?? $"Error {httpResp.StatusCode}");
        }

        public async Task<int> Editar(int id, AvionDto dto)
        {
            var httpResp = await _http.PutAsJsonAsync($"api/Aviones/editar/{id}", dto);
            var resp = await httpResp.Content.ReadFromJsonAsync<ResponseApi<int>>();

            if (resp is { EsCorrecto: true })
                return resp!.Valor;

            throw new Exception(resp?.Mensaje ?? $"Error {httpResp.StatusCode}");
        }

        public async Task<bool> Eliminar(int id)
        {
            var httpResp = await _http.DeleteAsync($"api/Aviones/eliminar/{id}");
            var resp = await httpResp.Content.ReadFromJsonAsync<ResponseApi<int>>();

            if (resp is { EsCorrecto: true })
                return true;

            throw new Exception(resp?.Mensaje ?? $"Error {httpResp.StatusCode}");
        }
    }
}
