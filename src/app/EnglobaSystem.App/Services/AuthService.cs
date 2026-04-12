using System.Net.Http.Json;
using Microsoft.JSInterop;
using EnglobaSystem.App.Auth; 
using EnglobaSystem.Shared.DTOs.Request; 

namespace EnglobaSystem.App.Services;

public class AuthService(HttpClient httpClient, ApiAuthenticationStateProvider authStateProvider, IJSRuntime jsRuntime)
{
    public async Task<bool> Login(LoginRequest loginRequest)
    {
        var response = await httpClient.PostAsJsonAsync("api/users/login", loginRequest);

        if (!response.IsSuccessStatusCode)
            return false;

        var loginResponse = await response.Content.ReadFromJsonAsync<LoginResponse>();

        if (loginResponse == null || string.IsNullOrEmpty(loginResponse.Token))
            return false;

        await jsRuntime.InvokeVoidAsync("localStorage.setItem", "authToken", loginResponse.Token);
        authStateProvider.MarkUserAsAuthenticated(loginResponse.Token);

        return true;
    }

    public async Task Logout()
    {
        await jsRuntime.InvokeVoidAsync("localStorage.removeItem", "authToken");
        authStateProvider.MarkUserAsLoggedOut();
    }
}

public record LoginResponse(string Token);