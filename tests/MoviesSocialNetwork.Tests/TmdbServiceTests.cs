using System.Collections.Concurrent;
using System.Net;
using System.Text;
using ESTG_Movies_Social_Network.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace MoviesSocialNetwork.Tests;

public class TmdbServiceTests
{
    [Fact]
    public async Task SearchReturnsMoviesAndSendsBearerToken()
    {
        using var fixture = new Fixture("test-token", _ =>
            Json(HttpStatusCode.OK, "{\"results\":[{\"id\":12,\"title\":\"The Matrix\"}]}"));

        var movies = await fixture.Service.GetMoviesAsync("search/movie", "The Matrix");

        var movie = Assert.Single(movies);

        Assert.Equal(12, movie.id);
        Assert.Equal("The Matrix", movie.title);
        Assert.Equal("Bearer test-token", fixture.Handler.Authorization);
        Assert.Contains("query=The%20Matrix", fixture.Handler.Urls.Single());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("invalid token")]
    public async Task InvalidTokenDoesNotSendRequest(string? token)
    {
        using var fixture = new Fixture(token, _ =>
            Json(HttpStatusCode.OK, "{}"));

        var movies = await fixture.Service.GetMoviesAsync("movie/popular");

        Assert.Empty(movies);
        Assert.Empty(fixture.Handler.Urls);
    }

    [Fact]
    public async Task UnauthorizedResponseReturnsEmptyMovies()
    {
        using var fixture = new Fixture("test-token", _ =>
            Json(HttpStatusCode.Unauthorized, "{}"));

        var movies = await fixture.Service.GetMoviesAsync("movie/popular");

        Assert.Empty(movies);
        Assert.Single(fixture.Handler.Urls);
    }

    [Fact]
    public async Task InvalidJsonReturnsEmptyMovies()
    {
        using var fixture = new Fixture("test-token", _ =>
            Json(HttpStatusCode.OK, "{invalid"));

        var movies = await fixture.Service.GetMoviesAsync("movie/popular");

        Assert.Empty(movies);
    }

    [Fact]
    public async Task NetworkFailureReturnsNullMovie()
    {
        using var fixture = new Fixture("test-token", _ =>
            throw new HttpRequestException("Network error"));

        var movie = await fixture.Service.GetMovieAsync(12);

        Assert.Null(movie);
    }

    [Fact]
    public async Task MovieDetailsAreDeserialized()
    {
        using var fixture = new Fixture("test-token", _ =>
            Json(HttpStatusCode.OK, "{\"id\":12,\"title\":\"The Matrix\"}"));

        var movie = await fixture.Service.GetMovieAsync(12);

        Assert.NotNull(movie);
        Assert.Equal(12, movie!.id);
        Assert.Equal("The Matrix", movie.title);
        Assert.Contains("/movie/12?", fixture.Handler.Urls.Single());
    }

    [Fact]
    public async Task MovieIdsAreDeduplicated()
    {
        using var fixture = new Fixture("test-token", request =>
        {
            var id = int.Parse(request.RequestUri!.Segments.Last());

            return Json(
                HttpStatusCode.OK,
                "{\"id\":" + id + ",\"title\":\"Movie\"}");
        });

        var movies = await fixture.Service.GetMoviesByIdsAsync(
            new[] { 12, 12, 24 });

        Assert.Equal(2, movies.Count);
        Assert.Contains(12, movies.Keys);
        Assert.Contains(24, movies.Keys);
        Assert.Equal(2, fixture.Handler.Urls.Count);
    }

    [Fact]
    public async Task TrailersIncludeOnlyYouTubeTrailersWithKeys()
    {
        using var fixture = new Fixture("test-token", _ =>
            Json(HttpStatusCode.OK,
                "{\"results\":[" +
                "{\"type\":\"Trailer\",\"site\":\"YouTube\",\"key\":\"abc\"}," +
                "{\"type\":\"Teaser\",\"site\":\"YouTube\",\"key\":\"def\"}," +
                "{\"type\":\"Trailer\",\"site\":\"Vimeo\",\"key\":\"ghi\"}," +
                "{\"type\":\"Trailer\",\"site\":\"YouTube\",\"key\":\"\"}" +
                "]}"));

        var trailers = await fixture.Service.GetTrailersAsync(12);

        Assert.NotNull(trailers);

        var trailer = Assert.Single(trailers!.results);

        Assert.Equal("abc", trailer.key);
    }

    private static HttpResponseMessage Json(HttpStatusCode status, string body)
    {
        return new HttpResponseMessage(status)
        {
            Content = new StringContent(
                body,
                Encoding.UTF8,
                "application/json")
        };
    }

    private sealed class Fixture : IDisposable
    {
        private readonly HttpClient client;

        public StubHandler Handler { get; }

        public TmdbService Service { get; }

        public Fixture(
            string? token,
            Func<HttpRequestMessage, HttpResponseMessage> respond)
        {
            Handler = new StubHandler(respond);

            client = new HttpClient(Handler)
            {
                BaseAddress = new Uri("https://example.test/3/")
            };

            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(
                    new Dictionary<string, string?>
                    {
                        ["Tmdb:ReadAccessToken"] = token
                    })
                .Build();

            Service = new TmdbService(
                client,
                configuration,
                NullLogger<TmdbService>.Instance);
        }

        public void Dispose()
        {
            client.Dispose();
        }
    }

    private sealed class StubHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, HttpResponseMessage> respond;

        public ConcurrentBag<string> Urls { get; } = new();

        public string? Authorization { get; private set; }

        public StubHandler(
            Func<HttpRequestMessage, HttpResponseMessage> respond)
        {
            this.respond = respond;
        }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            Urls.Add(request.RequestUri!.AbsoluteUri);

            Authorization = request.Headers.Authorization?.ToString();

            return Task.FromResult(respond(request));
        }
    }
}