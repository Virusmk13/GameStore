// DTOs/GameCreateDto.cs
namespace GameStoreApi.DTOs
{
    public class GameCreateDto
    {
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int AvailableLicenses { get; set; }
        public int DeveloperId { get; set; }
    }
}

// DTOs/ReviewCreateDto.cs
namespace GameStoreApi.DTOs
{
    public class ReviewCreateDto
    {
        public string Author { get; set; } = null!;
        public int Rating { get; set; }
        public string? Comment { get; set; }
    }
}
