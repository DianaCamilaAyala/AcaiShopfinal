using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace AcaiShop.Services
{
    public class CustomAuthStateProvider : AuthenticationStateProvider
    {
        private readonly ProtectedLocalStorage _localStorage;
        private ClaimsPrincipal _anonimo = new ClaimsPrincipal(new ClaimsIdentity());

        public CustomAuthStateProvider(ProtectedLocalStorage localStorage)
        {
            _localStorage = localStorage;
        }

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            try
            {
                var result = await _localStorage.GetAsync<string>("sesion_rol");
                var rol = result.Success ? result.Value : null;

                if (string.IsNullOrEmpty(rol))
                    return new AuthenticationState(_anonimo);

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, "Usuario Actual"),
                    new Claim(ClaimTypes.Role, rol)
                };

                var identity = new ClaimsIdentity(claims, "LocalStorageAuth");
                var principal = new ClaimsPrincipal(identity);

                return new AuthenticationState(principal);
            }
            catch
            {
                return new AuthenticationState(_anonimo);
            }
        }

        public async Task IniciarSesion(string rol)
        {
            await _localStorage.SetAsync("sesion_rol", rol);
            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        }

        public async Task CerrarSesion()
        {
            await _localStorage.DeleteAsync("sesion_rol");
            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(_anonimo)));
        }

        // fuerza a Blazor a leer el LocalStorage cuando el navegador ya está listo
        public void ActualizarEstado()
        {
            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        }
    }
}