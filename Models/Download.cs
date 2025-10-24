namespace GameStoreApi.Models
{
    public class Download
    {
        public string UserId { get; set; } = null!;
        public DateTime DownloadedAt { get; set; } = DateTime.UtcNow;
    }
}
