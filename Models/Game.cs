namespace GameStoreApi.Models
{
    public class Game
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int AvailableLicenses { get; set; }

        public Developer Developer { get; set; } = null!;

        public List<Review> Reviews { get; set; } = new();
        public List<Download> Downloads { get; set; } = new();
        public List<Game> Recommendations { get; set; } = new();
    }
}
