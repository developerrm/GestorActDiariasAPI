namespace GestorActDiariasAPI.Models
{
    public class Activity
    {
        public int Id { get; set; }
        
        public DateTime ActivityDate { get; set; }
        
        public string Description { get; set; } = string.Empty;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
