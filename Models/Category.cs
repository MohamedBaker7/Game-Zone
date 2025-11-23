namespace GameZone.Models
{
    public class Category : Basic
    {
        public ICollection<Game> Games { get; set; } = default!;

    }
}
