namespace EventRegistrationSystem.Models
{
    public class Registration
    {
        public int RegistrationId { get; set; }
        public int EventId { get; set; } 
        public string UserEmail { get; set; } = string.Empty;
        public DateTime RegisteredAt { get; set; } = DateTime.Now;

        // Navigation Property
        public Event? Event { get; set; }
    }
}
