using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using AcaiShop.Models;

namespace AcaiShop.Services
{
    public class ProductoService
    {
        private readonly ProtectedLocalStorage _localStorage;
        private const string Key = "productos_data";

        public ProductoService(ProtectedLocalStorage localStorage)
        {
            _localStorage = localStorage;
        }

        public async Task<List<Producto>> ObtenerProductosAsync()
        {
            try
            {
                var result = await _localStorage.GetAsync<List<Producto>>(Key);
                return result.Success && result.Value != null ? result.Value : new List<Producto>();
            }
            catch
            {
                return new List<Producto>();
            }
        }

        public async Task GuardarProductoAsync(Producto producto)
        {
            var lista = await ObtenerProductosAsync();
            producto.Id = lista.Any() ? lista.Max(p => p.Id) + 1 : 1;
            lista.Add(producto);
            await _localStorage.SetAsync(Key, lista);
        }
        
        public async Task ActualizarProductoAsync(Producto producto)
        {
            var lista = await ObtenerProductosAsync();
            var index = lista.FindIndex(p => p.Id == producto.Id);
            if (index != -1)
            {
                lista[index] = producto;
                await _localStorage.SetAsync(Key, lista);
            }
        }

        public async Task EliminarProductoAsync(int id)
        {
            var lista = await ObtenerProductosAsync();
            var item = lista.FirstOrDefault(p => p.Id == id);
            if (item != null)
            {
                lista.Remove(item);
                await _localStorage.SetAsync(Key, lista);
            }
        }
    }
}