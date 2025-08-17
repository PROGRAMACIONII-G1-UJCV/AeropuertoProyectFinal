// Aeropuerto.Cliente/Services/AeropuertoService.cs
using System.Net.Http.Json;
using AEROPUERTO.SHARED;

namespace Aeropuerto.Cliente.Services
{
    public class AeropuertoService : IAeropuertoService
    {
        private readonly HttpClient _http;
        public AeropuertoService(HttpClient http) => _http = http;

        public async Task<List<AeropuertoDto>> Lista()
        {
            var r = await _http.GetFromJsonAsync<ResponseApi<List<AeropuertoDto>>>("api/Aeropuerto/lista");
            if (r is { EsCorrecto: true, Valor: not null }) return r.Valor;
            throw new Exception(r?.Mensaje ?? "Error al listar aeropuertos");
        }

        public async Task<AeropuertoDto?> Buscar(int id)
        {
            var r = await _http.GetFromJsonAsync<ResponseApi<AeropuertoDto>>($"api/Aeropuerto/Buscar/{id}");
            if (r is { EsCorrecto: true }) return r!.Valor;
            throw new Exception(r?.Mensaje ?? "Aeropuerto no encontrado");
        }

        public async Task<int> Guardar(AeropuertoDto dto)
        {
            var resp = await _http.PostAsJsonAsync("api/Aeropuerto/Guardar", dto);
            var r = await resp.Content.ReadFromJsonAsync<ResponseApi<int>>();
            if (r is { EsCorrecto: true }) return r!.Valor;
            throw new Exception(r?.Mensaje ?? $"Error {resp.StatusCode}");
        }

        public async Task<int> Editar(int id, AeropuertoDto dto)
        {
            var resp = await _http.PutAsJsonAsync($"api/Aeropuerto/Editar/{id}", dto);
            var r = await resp.Content.ReadFromJsonAsync<ResponseApi<int>>();
            if (r is { EsCorrecto: true }) return r!.Valor;
            throw new Exception(r?.Mensaje ?? $"Error {resp.StatusCode}");
        }

        public async Task<bool> Eliminar(int id)
        {
            var resp = await _http.DeleteAsync($"api/Aeropuerto/Eliminar/{id}");
            var r = await resp.Content.ReadFromJsonAsync<ResponseApi<int>>();
            if (r is { EsCorrecto: true }) return true;
            throw new Exception(r?.Mensaje ?? $"Error {resp.StatusCode}");
        }
    }
}
