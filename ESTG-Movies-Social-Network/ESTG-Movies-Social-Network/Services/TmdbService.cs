using ESTG_Movies_Social_Network.Models;
using Newtonsoft.Json;
using System.Net.Http.Headers;

namespace ESTG_Movies_Social_Network.Services;

public sealed class TmdbService
{
    private readonly HttpClient client;
    private readonly string? token;
    private readonly ILogger<TmdbService> logger;

    public TmdbService(HttpClient client, IConfiguration configuration, ILogger<TmdbService> logger)
    {
        this.client = client;
        this.logger = logger;
        token = configuration["Tmdb:ReadAccessToken"]?.Trim();
    }

    private async Task<T?> GetAsync<T>(string path) where T : class
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            logger.LogWarning("TMDb access token is not configured.");
            return null;
        }

        if (token.Any(c => !char.IsLetterOrDigit(c) && c != '.' && c != '-' && c != '_'))
        {
            logger.LogWarning("TMDb access token format is invalid.");
            return null;
        }

        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, path);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            using var response = await client.SendAsync(request);
            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning("TMDb returned HTTP {StatusCode}.", (int)response.StatusCode);
                return null;
            }

            var content = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<T>(content);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            logger.LogWarning(ex, "TMDb request failed.");
            return null;
        }
    }

    public async Task<List<Class_Movie>> GetMoviesAsync(string path, string? query = null)
    {
        var url = $"{path}?language=en-US&page=1";
        if (query != null)
        {
            url += "&include_adult=false&query=" + Uri.EscapeDataString(query);
        }

        var result = await GetAsync<ResultadoApi>(url);
        return result?.Results ?? new List<Class_Movie>();
    }

    public Task<Movie_Details?> GetMovieAsync(int id)
    {
        return GetAsync<Movie_Details>($"movie/{id}?language=en-US");
    }

    public async Task<Dictionary<int, Movie_Details>> GetMoviesByIdsAsync(IEnumerable<int> ids)
    {
        using var limit = new SemaphoreSlim(4);
        var tasks = ids.Distinct().Select(async id =>
        {
            await limit.WaitAsync();
            try
            {
                return (Id: id, Movie: await GetMovieAsync(id));
            }
            finally
            {
                limit.Release();
            }
        });
        var results = await Task.WhenAll(tasks);
        return results.Where(r => r.Movie != null).ToDictionary(r => r.Id, r => r.Movie!);
    }

    public async Task<Class_Trailers?> GetTrailersAsync(int id)
    {
        var trailers = await GetAsync<Class_Trailers>($"movie/{id}/videos?language=en-US");
        if (trailers?.results == null)
        {
            return null;
        }

        trailers.results = trailers.results
            .Where(v => v.type == "Trailer" && v.site == "YouTube" && !string.IsNullOrWhiteSpace(v.key))
            .ToList();
        return trailers;
    }
}
