using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using LibraryManagement.Features.Data.Enums;
using System.Security.Claims;

namespace LibraryManagement.Features.Helpers
{
    public class AuthStateProvider : AuthenticationStateProvider
    {
        private readonly ProtectedLocalStorage _localStorage;
        private ClaimsPrincipal _anonymous = new ClaimsPrincipal(new ClaimsIdentity());

        public AuthStateProvider(ProtectedLocalStorage localStorage)
        {
            _localStorage = localStorage;
        }

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            try
            {
                // Adding a small delay to ensure JS interop is ready in some environments
                // although with prerender: false it should be ready.
                var userSessionStorageResult = await _localStorage.GetAsync<UserSession>("UserSession");
                var userSession = userSessionStorageResult.Success ? userSessionStorageResult.Value : null;

                if (userSession == null)
                    return new AuthenticationState(_anonymous);

                var claimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, userSession.Username),
                    new Claim(ClaimTypes.Role, userSession.Role.ToString()),
                    new Claim(ClaimTypes.NameIdentifier, userSession.Id.ToString())
                }, "custom"));

                return new AuthenticationState(claimsPrincipal);
            }
            catch
            {
                return new AuthenticationState(_anonymous);
            }
        }

        public async Task SetUser(int id, string username, Roles role)
        {
            var userSession = new UserSession { Id = id, Username = username, Role = role };
            await _localStorage.SetAsync("UserSession", userSession);

            var identity = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, role.ToString()),
                new Claim(ClaimTypes.NameIdentifier, id.ToString())
            }, "custom");

            var user = new ClaimsPrincipal(identity);
            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(user)));
        }

        public async Task Logout()
        {
            await _localStorage.DeleteAsync("UserSession");
            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(_anonymous)));
        }

        public async Task<UserSession?> GetCurrentUser()
        {
            try
            {
                var result = await _localStorage.GetAsync<UserSession>("UserSession");
                return result.Success ? result.Value : null;
            }
            catch
            {
                return null;
            }
        }
    }

    public class UserSession
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public Roles Role { get; set; }
    }
}
