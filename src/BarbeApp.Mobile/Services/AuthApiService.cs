using BarbeApp.Mobile.Models;
using Microsoft.Maui.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace BarbeApp.Mobile.Services
{
    
    public class AuthApiService : IAuthApiService
    {
        private readonly HttpClient _httpClient;

        
        private const string BaseAddress = "http://10.0.2.2:5000/api/v1/Auth/";

        public AuthApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri(BaseAddress);
        }

        public async Task<AuthResponseModel> LoginAsync(LoginRequestModel request)
        {
            
            var response = await _httpClient.PostAsJsonAsync("login", request);

            if (response.IsSuccessStatusCode)
            {
                var authResponse = await response.Content.ReadFromJsonAsync<AuthResponseModel>();
                if (authResponse?.Token != null)
                {
                    await SaveTokenAsync(authResponse.Token);
                }
                return authResponse;
            }

            
            var errorContent = await response.Content.ReadAsStringAsync();
            return new AuthResponseModel
            {
                IsSuccess = false,
                Message = $"Falha no login: {response.StatusCode} - {errorContent}"
            };
        }

        public async Task<AuthResponseModel> RegisterAsync(RegisterRequestModel request)
        {
            var response = await _httpClient.PostAsJsonAsync("register", request);

            if (response.IsSuccessStatusCode)
            {
                
                return await response.Content.ReadFromJsonAsync<AuthResponseModel>();
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            return new AuthResponseModel
            {
                IsSuccess = false,
                Message = $"Falha no registro: {response.StatusCode} - {errorContent}"
            };
        }

        public Task SaveTokenAsync(string token)
        {
            
            return SecureStorage.SetAsync("jwt_token", token);
        }

        public Task<string> GetTokenAsync()
        {
            return SecureStorage.GetAsync("jwt_token");
        }
    }
}
