namespace GameStoreApi.Models
{
    public class GameRecommendation
    {
        public int GameId { get; set; }          // jocul de bază
        public int RecommendedGameId { get; set; } // jocul recomandat

        public Game? Game { get; set; }
        public Game? RecommendedGame { get; set; }
    }
}
