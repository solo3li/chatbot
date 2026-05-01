using System.ComponentModel.DataAnnotations;

namespace AntChat.Models
{
    public class ChatSession
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        
        [Required]
        public string Title { get; set; } = "New Chat";
        
        [Required]
        public string Username { get; set; } = string.Empty;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public List<Message> Messages { get; set; } = new();
    }
}
