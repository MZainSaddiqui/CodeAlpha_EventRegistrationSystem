namespace EventRegistrationSystem.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty; // Example: Tech, Music, Sports

        // Ek Category mein bahut saare Events ho sakte hain
        public ICollection<Event>? Event { get; set; }
    }
}