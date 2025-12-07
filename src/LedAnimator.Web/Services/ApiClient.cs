using System.Net.Http.Json;
using LedAnimator.Shared.DTOs;

namespace LedAnimator.Web.Services;

public class ApiClient
{
    private readonly HttpClient _httpClient;
    private string? _apiKey;

    public ApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public void SetApiKey(string? apiKey)
    {
        _apiKey = apiKey;
        if (!string.IsNullOrEmpty(apiKey))
        {
            _httpClient.DefaultRequestHeaders.Remove("X-Api-Key");
            _httpClient.DefaultRequestHeaders.Add("X-Api-Key", apiKey);
        }
    }

    // Devices
    public async Task<List<DeviceDto>> GetDevicesAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<DeviceDto>>("/api/devices") ?? [];
    }

    public async Task<DeviceDto?> GetDeviceAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<DeviceDto>($"/api/devices/{id}");
    }

    public async Task<DeviceDto?> CreateDeviceAsync(CreateDeviceDto dto)
    {
        var response = await _httpClient.PostAsJsonAsync("/api/devices", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<DeviceDto>();
    }

    public async Task UpdateDeviceAsync(int id, UpdateDeviceDto dto)
    {
        var response = await _httpClient.PutAsJsonAsync($"/api/devices/{id}", dto);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteDeviceAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"/api/devices/{id}");
        response.EnsureSuccessStatusCode();
    }

    // Segments
    public async Task<List<SegmentDto>> GetSegmentsAsync(int deviceId)
    {
        return await _httpClient.GetFromJsonAsync<List<SegmentDto>>($"/api/segments/device/{deviceId}") ?? [];
    }

    public async Task<SegmentDto?> CreateSegmentAsync(CreateSegmentDto dto)
    {
        var response = await _httpClient.PostAsJsonAsync("/api/segments", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<SegmentDto>();
    }

    public async Task DeleteSegmentAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"/api/segments/{id}");
        response.EnsureSuccessStatusCode();
    }

    // Effects
    public async Task<List<EffectDto>> GetEffectsAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<EffectDto>>("/api/effects") ?? [];
    }

    public async Task<EffectDto?> CreateEffectAsync(CreateEffectDto dto)
    {
        var response = await _httpClient.PostAsJsonAsync("/api/effects", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<EffectDto>();
    }

    public async Task UpdateEffectAsync(int id, UpdateEffectDto dto)
    {
        var response = await _httpClient.PutAsJsonAsync($"/api/effects/{id}", dto);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteEffectAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"/api/effects/{id}");
        response.EnsureSuccessStatusCode();
    }

    // Playlists
    public async Task<List<PlaylistDto>> GetPlaylistsAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<PlaylistDto>>("/api/playlists") ?? [];
    }

    public async Task<PlaylistDto?> CreatePlaylistAsync(CreatePlaylistDto dto)
    {
        var response = await _httpClient.PostAsJsonAsync("/api/playlists", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<PlaylistDto>();
    }

    public async Task DeletePlaylistAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"/api/playlists/{id}");
        response.EnsureSuccessStatusCode();
    }

    // API Keys
    public async Task<List<ApiKeyDto>> GetApiKeysAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<ApiKeyDto>>("/api/apikeys") ?? [];
    }

    public async Task<ApiKeyCreatedDto?> CreateApiKeyAsync(CreateApiKeyDto dto)
    {
        var response = await _httpClient.PostAsJsonAsync("/api/apikeys", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ApiKeyCreatedDto>();
    }

    public async Task DeleteApiKeyAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"/api/apikeys/{id}");
        response.EnsureSuccessStatusCode();
    }

    // Animation
    public async Task<AnimationResponse?> TriggerAnimationAsync(AnimationRequest request)
    {
        var query = $"?deviceId={request.DeviceId}&runtimeInMs={request.RuntimeInMs}";
        if (request.EffectId.HasValue)
            query += $"&effectId={request.EffectId}";
        if (request.PlaylistId.HasValue)
            query += $"&playlistId={request.PlaylistId}";
        if (request.SegmentId.HasValue)
            query += $"&segmentId={request.SegmentId}";
        if (request.Brightness.HasValue)
            query += $"&brightness={request.Brightness}";
        if (request.Speed.HasValue)
            query += $"&speed={request.Speed}";
        if (!string.IsNullOrEmpty(request.Color))
            query += $"&color={Uri.EscapeDataString(request.Color)}";

        var response = await _httpClient.GetAsync($"/api/animate{query}");
        return await response.Content.ReadFromJsonAsync<AnimationResponse>();
    }

    public string GetAnimationUrl(AnimationRequest request, string baseUrl)
    {
        var query = $"?deviceId={request.DeviceId}&runtimeInMs={request.RuntimeInMs}";
        if (request.EffectId.HasValue)
            query += $"&effectId={request.EffectId}";
        if (request.PlaylistId.HasValue)
            query += $"&playlistId={request.PlaylistId}";
        if (request.SegmentId.HasValue)
            query += $"&segmentId={request.SegmentId}";
        if (request.Brightness.HasValue)
            query += $"&brightness={request.Brightness}";
        if (request.Speed.HasValue)
            query += $"&speed={request.Speed}";
        if (!string.IsNullOrEmpty(request.Color))
            query += $"&color={Uri.EscapeDataString(request.Color)}";
        if (!string.IsNullOrEmpty(_apiKey))
            query += $"&api_key={_apiKey}";

        return $"{baseUrl}/api/animate{query}";
    }
}
