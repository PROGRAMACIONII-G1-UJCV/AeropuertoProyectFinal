using System.Net.Http.Json;
using AEROPUERTO.SHARED;

namespace Aeropuerto.Cliente.Services
{
    public class AerolineaService : IAerolineaService
    {
        private readonly HttpClient _http;
        public AerolineaService(HttpClient http) => _http = http;

        public async Task<List<AerolineaDto>> Lista()
        {
            var r = await _http.GetFromJsonAsync<ResponseApi<List<AerolineaDto>>>("api/Aerolinea/lista");
            if (r is { EsCorrecto: true, Valor: not null }) return r.Valor!;
            throw new Exception(r?.Mensaje ?? "Error al listar aerolíneas");
        }

        public async Task<AerolineaDto?> Buscar(int id)
        {
            var r = await _http.GetFromJsonAsync<ResponseApi<AerolineaDto>>($"api/Aerolinea/Buscar/{id}");
            if (r is { EsCorrecto: true }) return r.Valor;
            throw new Exception(r?.Mensaje ?? "Aerolínea no encontrada");
        }

        public async Task<int> Guardar(AerolineaDto dto)
        {
            var resp = await _http.PostAsJsonAsync("api/Aerolinea/Guardar", dto);
            var r = await resp.Content.ReadFromJsonAsync<ResponseApi<int>>();
            if (r is { EsCorrecto: true }) return r!.Valor;
            throw new Exception(r?.Mensaje ?? $"Error {resp.StatusCode}");
        }

        public async Task<int> Editar(int id, AerolineaDto dto)
        {
            var resp = await _http.PutAsJsonAsync($"api/Aerolinea/Editar/{id}", dto);
            var r = await resp.Content.ReadFromJsonAsync<ResponseApi<int>>();
            if (r is { EsCorrecto: true }) return r!.Valor;
            throw new Exception(r?.Mensaje ?? $"Error {resp.StatusCode}");
        }

        public async Task<bool> Eliminar(int id)
        {
            var resp = await _http.DeleteAsync($"api/Aerolinea/Eliminar/{id}");
            var r = await resp.Content.ReadFromJsonAsync<ResponseApi<int>>();
            if (r is { EsCorrecto: true }) return true;
            throw new Exception(r?.Mensaje ?? $"Error {resp.StatusCode}");
        }
    }
}
