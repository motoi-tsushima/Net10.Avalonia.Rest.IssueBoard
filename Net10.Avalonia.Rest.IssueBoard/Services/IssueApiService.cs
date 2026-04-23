using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Net.Http.Json;
using Shared.Rest.IssueBoard.Dtos;

namespace Net10.Avalonia.Rest.IssueBoard.Services;

public class IssueApiService
{
    private readonly HttpClient _http;

    public IssueApiService()
    {
        _http = new HttpClient { BaseAddress = new Uri("http://localhost:5009") };
    }

    public Task<List<IssueDto>?> GetAllAsync() =>
        _http.GetFromJsonAsync<List<IssueDto>>("api/issues");

    public Task<IssueDto?> GetByIdAsync(int id) =>
        _http.GetFromJsonAsync<IssueDto>($"api/issues/{id}");

    public async Task<IssueDto?> CreateAsync(CreateIssueDto dto)
    {
        var response = await _http.PostAsJsonAsync("api/issues", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<IssueDto>();
    }

    public async Task<IssueDto?> UpdateAsync(int id, UpdateIssueDto dto)
    {
        var response = await _http.PutAsJsonAsync($"api/issues/{id}", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<IssueDto>();
    }

    public async Task DeleteAsync(int id)
    {
        var response = await _http.DeleteAsync($"api/issues/{id}");
        response.EnsureSuccessStatusCode();
    }
}
