namespace Memtology.Data.Entities;

public class GameParticipant
{
    public Guid Id { get; set; }
    public Guid GameId { get; set; }
    public Game Game { get; set; } = null!;

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public int Score { get; set; }
    public int Placement { get; set; }
}