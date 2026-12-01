using System.Net.Http.Json;
using OnlineShop.Domain.DTOs;

namespace OnlineShop.Domain.Services;

public class ExternalContactsService
{
    private readonly HttpClient _httpClient;

    public ExternalContactsService(HttpClient httpClient)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
    }

    public async Task<ExternalUser?> GetUserAsync(int id, CancellationToken token)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id, nameof(id));
        return await _httpClient.GetFromJsonAsync<ExternalUser>($"users/{id}", token);
    }

    // Паралельне завантаження через Task.WhenAll
    public async Task<List<ExternalUser>> GetUsersConcurrentAsync(IEnumerable<int> ids, CancellationToken token)
    {
        ArgumentNullException.ThrowIfNull(ids);

        var tasks = ids.Select(id => GetUserAsync(id, token));
        ExternalUser?[] results = await Task.WhenAll(tasks);

        return results.Where(u => u is not null).Cast<ExternalUser>().ToList();
    }

    // Послідовне завантаження (для порівняння часу у додатковому завданні)
    public async Task<List<ExternalUser>> GetUsersSequentialAsync(IEnumerable<int> ids, CancellationToken token)
    {
        ArgumentNullException.ThrowIfNull(ids);

        var users = new List<ExternalUser>();
        foreach (int id in ids)
        {
            var user = await GetUserAsync(id, token);
            if (user is not null)
            {
                users.Add(user);
            }
        }
        return users;
    }
}