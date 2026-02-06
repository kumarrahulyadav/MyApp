namespace MyApp.Domain.Entities
{
    public class MobileMessage
    {
        public int Id { get; set; }
        public string Message { get; set; } = string.Empty;
        public DateTime ReceivedAt { get; set; }
    }
}
