using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using AcaiShop.Models;

namespace AcaiShop.Services
{
    public class VentaService
    {
        private readonly ProtectedLocalStorage _localStorage;
        private const string Key = "ventas_data";

        public VentaService(ProtectedLocalStorage localStorage)
        {
            _localStorage = localStorage;
        }

        public async Task<List<Venta>> ObtenerVentasAsync()
        {
            try
            {
                var result = await _localStorage.GetAsync<List<Venta>>(Key);
                return result.Success && result.Value != null ? result.Value : new List<Venta>();
            }
            catch
            {
                return new List<Venta>();
            }
        }

        public async Task GuardarVentaAsync(Venta venta)
        {
            var lista = await ObtenerVentasAsync();
            venta.Id = lista.Any() ? lista.Max(v => v.Id) + 1 : 1;
            lista.Add(venta);
            await _localStorage.SetAsync(Key, lista);
        }
    }
}