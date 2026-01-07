public class Conversation
{
    public int Id { get; set; }

    public string Type { get; set; } = null!;
    public string Title { get; set; } = null!;

    public ICollection<Message> Messages { get; set; } = new List<Message>();
}
