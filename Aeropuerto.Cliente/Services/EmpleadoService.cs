using System.Net.Http.Json;
using AEROPUERTO.SHARED;

namespace Aeropuerto.Cliente.Services
{
    public class EmpleadoService : IEmpleadoService
    {
        private readonly HttpClient _http;
        public EmpleadoService(HttpClient http) => _http = http;

        public async Task<List<EmpleadoDto>> Lista()
        {
            var r = await _http.GetFromJsonAsync<ResponseApi<List<EmpleadoDto>>>("api/Empleado/lista");
            if (r is { EsCorrecto: true, Valor: not null }) return r.Valor!;
            throw new Exception(r?.Mensaje ?? "Error al listar empleados");
        }

        public async Task<EmpleadoDto?> Buscar(int id)
        {
            var r = await _http.GetFromJsonAsync<ResponseApi<EmpleadoDto>>($"api/Empleado/Buscar/{id}");
            if (r is { EsCorrecto: true }) return r.Valor;
            throw new Exception(r?.Mensaje ?? "Empleado no encontrado");
        }

        public async Task<int> Guardar(EmpleadoDto dto)
        {
            var resp = await _http.PostAsJsonAsync("api/Empleado/Guardar", dto);
            var r = await resp.Content.ReadFromJsonAsync<ResponseApi<int>>();
            if (r is { EsCorrecto: true }) return r!.Valor;
            throw new Exception(r?.Mensaje ?? $"Error {resp.StatusCode}");
        }

        public async Task<int> Editar(int id, EmpleadoDto dto)
        {
            var resp = await _http.PutAsJsonAsync($"api/Empleado/Editar/{id}", dto);
            var r = await resp.Content.ReadFromJsonAsync<ResponseApi<int>>();
            if (r is { EsCorrecto: true }) return r!.Valor;
            throw new Exception(r?.Mensaje ?? $"Error {resp.StatusCode}");
        }

        public async Task<bool> Eliminar(int id)
        {
            var resp = await _http.DeleteAsync($"api/Empleado/Eliminar/{id}");
            var r = await resp.Content.ReadFromJsonAsync<ResponseApi<int>>();
            if (r is { EsCorrecto: true }) return true;
            throw new Exception(r?.Mensaje ?? $"Error {resp.StatusCode}");
        }
    }
}
