namespace EventRegistrationSystem.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty; // Hash format mein hona chahiye real app mein
        public string Role { get; set; } = "User"; // Admin ya User

        // Ek user bahut saare events mein register kar sakta hai
        public ICollection<Registration>? Registrations { get; set; }
    }
}