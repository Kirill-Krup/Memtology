namespace Memtology.Data.Entities;

public class MemeCard
{
    public Guid Id { get; set; }
    public string ImageUrl { get; set; } = "";
    public string? Tag {get; set;} = "";
    public Guid? OwnerUserId { get; set; }   // if this id == null => this card is from global memes(for all users)
    public User? Owner { get; set; }
    public List<UserMemeCollection> Collections { get; set; } = new();
}