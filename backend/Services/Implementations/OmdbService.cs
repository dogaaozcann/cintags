using System.Text.Json;
using Cintags.API.DTOs.Film;
using Cintags.API.Services.Interfaces;namespace Cintags.API.Services.Implementations
{
public class OmdbService : IOmdbService
{
private readonly IHttpClientFactory _httpClientFactory;
private readonly IConfiguration _configuration;
private const string API_KEY = "30cd49a7";    public OmdbService(IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }    public async Task<OmdbFilmDto?> SearchFilmAsync(string title)
    {
        try
        {
            var client = _httpClientFactory.CreateClient("OMDb");
            var encodedTitle = Uri.EscapeDataString(title);
            var response = await client.GetAsync($"?apikey={API_KEY}&t={encodedTitle}");            if (!response.IsSuccessStatusCode)
            {
                return null;
            }            var content = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };            var omdbResponse = JsonSerializer.Deserialize<OmdbApiResponse>(content, options);            if (omdbResponse?.Response == "False")
            {
                return null;
            }            return new OmdbFilmDto
            {
                Title = omdbResponse?.Title ?? string.Empty,
                Year = omdbResponse?.Year ?? string.Empty,
                Rated = omdbResponse?.Rated ?? string.Empty,
                Released = omdbResponse?.Released ?? string.Empty,
                Runtime = omdbResponse?.Runtime ?? string.Empty,
                Genre = omdbResponse?.Genre ?? string.Empty,
                Director = omdbResponse?.Director ?? string.Empty,
                Plot = omdbResponse?.Plot ?? string.Empty,
                Poster = omdbResponse?.Poster ?? string.Empty,
                ImdbRating = omdbResponse?.ImdbRating ?? string.Empty,
                ImdbID = omdbResponse?.ImdbID ?? string.Empty,
                Type = omdbResponse?.Type ?? string.Empty
            };
        }
        catch (Exception ex)
        {
            // Log error
            Console.WriteLine($"OMDb API Error: {ex.Message}");
            return null;
        }
    }    // Internal class for JSON deserialization
    private class OmdbApiResponse
    {
        public string? Title { get; set; }
        public string? Year { get; set; }
        public string? Rated { get; set; }
        public string? Released { get; set; }
        public string? Runtime { get; set; }
        public string? Genre { get; set; }
        public string? Director { get; set; }
        public string? Plot { get; set; }
        public string? Poster { get; set; }
        public string? ImdbRating { get; set; }
        public string? ImdbID { get; set; }
        public string? Type { get; set; }
        public string? Response { get; set; }
    }
}
}