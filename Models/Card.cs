// GreedIslandApp/Models/Card.cs
namespace GreedIslandApp.Models
{
    public class Card
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Rarity { get; set; }
        public required string ImageUrl { get; set; }
        // Add other properties here
    }
}
