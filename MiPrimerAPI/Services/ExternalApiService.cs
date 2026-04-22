using System.Text.Json;
using MiPrimerAPI.DTOs;

namespace MiPrimerAPI.Services;

public class ExternalApiService
{
    private readonly HttpClient _httpClient;

    public ExternalApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<UserDto>> GetUsersAsync()
    {
        var response = await _httpClient.GetAsync("https://reqres.in/api/users?page=1");
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        var users = JsonSerializer.Deserialize<UserResponseDto>(content,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        return users?.Data ?? new List<UserDto>();
    }
}
