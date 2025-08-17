// Aeropuerto.Cliente/Services/VueloService.cs
using System.Net.Http.Json;
using AEROPUERTO.SHARED;

namespace Aeropuerto.Cliente.Services
{
    public class VueloService : IVueloService
    {
        private readonly HttpClient _http;
        public VueloService(HttpClient http) => _http = http;

        public async Task<List<VueloDto>> Lista()
        {
            var resp = await _http.GetFromJsonAsync<ResponseApi<List<VueloDto>>>("api/Vuelos/lista");
            if (resp is { EsCorrecto: true }) return resp!.Valor!;
            throw new Exception(resp?.Mensaje);
        }

        public async Task<VueloDto> Buscar(int id)
        {
            var resp = await _http.GetFromJsonAsync<ResponseApi<VueloDto>>($"api/Vuelos/buscar/{id}");
            if (resp is { EsCorrecto: true }) return resp!.Valor!;
            throw new Exception(resp?.Mensaje);
        }

        public async Task<int> Guardar(VueloDto dto)
        {
            var httpResp = await _http.PostAsJsonAsync("api/Vuelos/guardar", dto);
            var resp = await httpResp.Content.ReadFromJsonAsync<ResponseApi<int>>();
            if (resp is { EsCorrecto: true }) return resp!.Valor!;
            throw new Exception(resp?.Mensaje ?? $"Error {httpResp.StatusCode}");
        }

        public async Task<int> Editar(int id, VueloDto dto)
        {
            var httpResp = await _http.PutAsJsonAsync($"api/Vuelos/editar/{id}", dto);
            var resp = await httpResp.Content.ReadFromJsonAsync<ResponseApi<int>>();
            if (resp is { EsCorrecto: true }) return resp!.Valor!;
            throw new Exception(resp?.Mensaje ?? $"Error {httpResp.StatusCode}");
        }

        public async Task<bool> Eliminar(int id)
        {
            var httpResp = await _http.DeleteAsync($"api/Vuelos/eliminar/{id}");
            var resp = await httpResp.Content.ReadFromJsonAsync<ResponseApi<int>>();
            if (resp is { EsCorrecto: true }) return true;
            throw new Exception(resp?.Mensaje ?? $"Error {httpResp.StatusCode}");
        }
    }
}
