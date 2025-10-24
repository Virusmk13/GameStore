namespace GameStoreApi.DTOs
{
    public class ReviewCreateDto
    {
        public string Author { get; set; } = null!;
        public int Rating { get; set; } // 1–5, poate adaugi validare mai târziu
        public string? Comment { get; set; }
    }
}
