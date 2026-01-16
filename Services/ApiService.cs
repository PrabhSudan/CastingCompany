using CastingCompany.Interface;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace CastingCompany.Services
{
    public class ApiService : IApiService
    {
        private readonly HttpClient _httpClient;
        private readonly TokenService _tokenService;

        public ApiService(HttpClient httpClient, TokenService tokenService)
        {
            _httpClient = httpClient;
            _tokenService = tokenService;
        }

        private async Task AddBearerTokenAsync()
        {
            var token = await _tokenService.GetTokenAsync();
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }
        }
        [HttpGet]
        public async Task<T> GetAsync<T>(string url)
        {
            await AddBearerTokenAsync();
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return System.Text.Json.JsonSerializer.Deserialize<T>(json, new System.Text.Json.JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }
        [HttpPost]
        public async Task<TResponse> PostAsync<TRequest, TResponse>(string url, TRequest data)
        {
            await AddBearerTokenAsync();
            var json = System.Text.Json.JsonSerializer.Serialize(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(url, content);
            response.EnsureSuccessStatusCode();
            var resultJson = await response.Content.ReadAsStringAsync();
            return System.Text.Json.JsonSerializer.Deserialize<TResponse>(resultJson, new System.Text.Json.JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }
        [HttpPut]
        public async Task PutAsync<TRequest>(string url, TRequest data)
        {
            await AddBearerTokenAsync();
            var json = System.Text.Json.JsonSerializer.Serialize(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync(url, content);
            response.EnsureSuccessStatusCode();
        }
        [HttpDelete]
        public async Task DeleteAsync(string url)
        {
            await AddBearerTokenAsync();
            var response = await _httpClient.DeleteAsync(url);
            response.EnsureSuccessStatusCode();
        }
    }
}
