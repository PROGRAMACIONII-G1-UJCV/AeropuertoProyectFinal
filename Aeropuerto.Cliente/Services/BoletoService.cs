using System.Net.Http.Json;
using AEROPUERTO.SHARED;

namespace Aeropuerto.Cliente.Services
{
    public class BoletoService : IBoletoService
    {
        private readonly HttpClient _http;
        public BoletoService(HttpClient http) => _http = http;

        public async Task<List<BoletoDto>> Lista()
        {
            var r = await _http.GetFromJsonAsync<ResponseApi<List<BoletoDto>>>("api/Boletos/lista");
            if (r is { EsCorrecto: true }) return r!.Valor!;
            throw new Exception(r?.Mensaje);
        }

        public async Task<BoletoDto> Buscar(int id)
        {
            var r = await _http.GetFromJsonAsync<ResponseApi<BoletoDto>>($"api/Boletos/buscar/{id}");
            if (r is { EsCorrecto: true }) return r!.Valor!;
            throw new Exception(r?.Mensaje);
        }

        public async Task<int> Guardar(BoletoDto dto)
        {
            var resp = await _http.PostAsJsonAsync("api/Boletos/guardar", dto);
            var r = await resp.Content.ReadFromJsonAsync<ResponseApi<int>>();
            if (r is { EsCorrecto: true }) return r!.Valor!;
            throw new Exception(r?.Mensaje ?? $"Error {resp.StatusCode}");
        }

        public async Task<int> Editar(int id, BoletoDto dto)
        {
            var resp = await _http.PutAsJsonAsync($"api/Boletos/editar/{id}", dto);
            var r = await resp.Content.ReadFromJsonAsync<ResponseApi<int>>();
            if (r is { EsCorrecto: true }) return r!.Valor!;
            throw new Exception(r?.Mensaje ?? $"Error {resp.StatusCode}");
        }

        public async Task<bool> Eliminar(int id)
        {
            var resp = await _http.DeleteAsync($"api/Boletos/eliminar/{id}");
            var r = await resp.Content.ReadFromJsonAsync<ResponseApi<int>>();
            if (r is { EsCorrecto: true }) return true;
            throw new Exception(r?.Mensaje ?? $"Error {resp.StatusCode}");
        }

        public async Task<List<VueloMinDto>> VuelosMin()
        {
            var r = await _http.GetFromJsonAsync<ResponseApi<List<VueloMinDto>>>("api/Boletos/vuelos-min");
            if (r is { EsCorrecto: true }) return r!.Valor!;
            throw new Exception(r?.Mensaje);
        }

        public async Task<List<PasajeroMinDto>> PasajerosMin()
        {
            var r = await _http.GetFromJsonAsync<ResponseApi<List<PasajeroMinDto>>>("api/Boletos/pasajeros-min");
            if (r is { EsCorrecto: true }) return r!.Valor!;
            throw new Exception(r?.Mensaje);
        }
    }
}
