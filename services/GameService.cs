using Gamehub.Models;
using System.Net.Http.Json;
using System.Net.Http;
using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace Gamehub.Services
{
    public class GameService
    {
        private readonly HttpClient _http;
        private readonly ILogger<GameService> _logger;

        public GameService(HttpClient http, ILogger<GameService> logger)
        {
            _http = http;
            _logger = logger;
        }

        public async Task<List<Game>> GetGamesAsync()
        {
            try
            {
                var games = await _http.GetFromJsonAsync<List<Game>>("games");

                return games ?? new List<Game>();
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Unable to connect to the games API.");
            }
            catch (TaskCanceledException ex)
            {
                _logger.LogError(ex, "The games API request timed out.");
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Unable to read the games API response.");
            }

            return new List<Game>();
        }

        public async Task<Game?> GetGameByIdAsync(int id)
        {
            try
            {
                var game = await _http.GetFromJsonAsync<Game>($"game?id={id}");

                return game;
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Unable to retrieve game {GameId}.", id);
            }
            catch (TaskCanceledException ex)
            {
                _logger.LogError(ex, "The request for game {GameId} timed out.", id);
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Unable to read game {GameId}.", id);
            }

            return null;
        }
    }
}