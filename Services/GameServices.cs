using GameStoreApi.DTOs;
using GameStoreApi.Models;

namespace GameStoreApi.Services
{
    public class GameService
    {
        private static List<Game> _games = new();
        private static List<Developer> _developers = new();
        private static List<GameRecommendation> _recommendations = new();

        private static int _nextGameId = 1;
        private static int _nextDevId = 1;

        public GameService()
        {
            // Inițializare minimală, ca să nu ai erori de developer lipsă
            if (_developers.Count == 0)
            {
                _developers.Add(new Developer { Id = _nextDevId++, Name = "Default Dev" });
            }
        }

        // Creează un joc nou și îl asociază cu un developer
        public Game CreateGame(GameCreateDto dto)
        {
            var dev = _developers.FirstOrDefault(d => d.Id == dto.DeveloperId)
                      ?? _developers.First(); // fallback la primul developer existent

            var game = new Game
            {
                Id = _nextGameId++,
                Title = dto.Title,
                Description = dto.Description,
                Price = dto.Price,
                AvailableLicenses = dto.AvailableLicenses,
                Developer = dev
            };

            _games.Add(game);
            dev.Games.Add(game);

            return game;
        }

        // Returnează un joc după ID
        public Game? GetGameById(int id)
        {
            return _games.FirstOrDefault(g => g.Id == id);
        }

        // Adaugă o recenzie pentru un joc
        public void AddReview(int gameId, ReviewCreateDto dto)
        {
            var game = GetGameById(gameId) ?? throw new InvalidOperationException("Game not found.");

            game.Reviews.Add(new Review
            {
                Author = dto.Author,
                Rating = dto.Rating,
                Comment = dto.Comment
            });
        }

        // Înregistrează o descărcare și scade licențele disponibile
        public void RegisterDownload(int gameId, string userId)
        {
            var game = GetGameById(gameId) ?? throw new InvalidOperationException("Game not found.");
            if (game.AvailableLicenses <= 0)
                throw new InvalidOperationException("No licenses available.");

            game.AvailableLicenses--;
            game.Downloads.Add(new Download { UserId = userId });
        }

        // Adaugă o recomandare între două jocuri
        public void AddRecommendation(int gameId, int recommendedGameId)
        {
            var game = GetGameById(gameId);
            var recommended = GetGameById(recommendedGameId);

            if (game == null || recommended == null)
                throw new InvalidOperationException("One or both games not found.");

            if (game.Id == recommended.Id)
                throw new InvalidOperationException("Cannot recommend itself.");

            if (_recommendations.Any(r => r.GameId == gameId && r.RecommendedGameId == recommendedGameId))
                return; // deja există

            _recommendations.Add(new GameRecommendation
            {
                GameId = gameId,
                RecommendedGameId = recommendedGameId,
                Game = game,
                RecommendedGame = recommended
            });

            game.Recommendations.Add(recommended);
        }

        // Caută jocuri după titlu
        public List<Game> SearchGames(string title)
        {
            return _games
                .Where(g => g.Title.Contains(title, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        // Returnează toți developerii (utile pentru test)
        public List<Developer> GetDevelopers() => _developers;

        // Creează un developer nou
        public Developer CreateDeveloper(string name)
        {
            var dev = new Developer { Id = _nextDevId++, Name = name };
            _developers.Add(dev);
            return dev;
        }
    }
}
