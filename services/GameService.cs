using Gamehub.Models;
using System.Net.Http.Json;

namespace Gamehub.Services
{
    public class GameService
    {
        private readonly HttpClient _http;

        public GameService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<Game>> GetGamesAsync()
        {
            var games = await _http.GetFromJsonAsync<List<Game>>("games");

            return games ?? new List<Game>();
        }
        public async Task<Game?> GetGameByIdAsync(int id)
        {
            var game = await _http.GetFromJsonAsync<Game>($"game?id={id}");

            return game;
        }
    }
}