namespace EventRegistrationSystem.Models
{
    public class Event
    {
        public int EventId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Location { get; set; } = string.Empty;
        public int MaxCapacity { get; set; } // Kitne log register kar sakte hain

        // Foreign Key for Category
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        // Is event mein kitne log register hue hain
        public ICollection<Registration>? Registrations { get; set; }
    }
}