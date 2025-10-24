namespace GameStoreApi.DTOs
{
    public class GameDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int AvailableLicenses { get; set; }
        public string DeveloperName { get; set; } = null!;
    }
}
