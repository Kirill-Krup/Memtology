namespace Memtology.Data.Entities;

public class UserMemeCollection
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public User Owner { get; set; } = null!;
    public string Name { get; set; } = "";

    public List<MemeCard> Cards { get; set; } = new();
}