namespace GameStoreApi.Models
{
    public class Developer
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public List<Game> Games { get; set; } = new();
    }
}
