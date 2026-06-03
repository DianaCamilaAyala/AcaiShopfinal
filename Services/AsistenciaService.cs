using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using AcaiShop.Models;

namespace AcaiShop.Services
{
    public class AsistenciaService
    {
        private readonly ProtectedLocalStorage _localStorage;
        private const string Key = "asistencias_data";

        public AsistenciaService(ProtectedLocalStorage localStorage)
        {
            _localStorage = localStorage;
        }

        public async Task<List<Asistencia>> ObtenerAsistenciasAsync()
        {
            try
            {
                var result = await _localStorage.GetAsync<List<Asistencia>>(Key);
                return result.Success && result.Value != null ? result.Value : new List<Asistencia>();
            }
            catch
            {
                return new List<Asistencia>();
            }
        }

        public async Task GuardarAsistenciaAsync(Asistencia asistencia)
        {
            var lista = await ObtenerAsistenciasAsync();
            asistencia.Id = lista.Any() ? lista.Max(a => a.Id) + 1 : 1;
            lista.Add(asistencia);
            await _localStorage.SetAsync(Key, lista);
        }

        public async Task MarcarSalidaAsync(int id)
        {
            var lista = await ObtenerAsistenciasAsync();
            var index = lista.FindIndex(a => a.Id == id);
            if (index != -1)
            {
                lista[index].FechaHoraSalida = DateTime.Now;
                await _localStorage.SetAsync(Key, lista);
            }
        }

        public async Task EliminarAsistenciaAsync(int id)
        {
            var lista = await ObtenerAsistenciasAsync();
            var item = lista.FirstOrDefault(a => a.Id == id);
            if (item != null)
            {
                lista.Remove(item);
                await _localStorage.SetAsync(Key, lista);
            }
        }
    }
}