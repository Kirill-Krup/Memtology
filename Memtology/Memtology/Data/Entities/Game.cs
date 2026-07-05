namespace Memtology.Data.Entities;

public class Game
{
    public Guid Id { get; set; }
    public string RoomCode { get; set; } = "";
    public DateTime PlayedAt { get; set; }

    public List<GameParticipant> Participants { get; set; } = new();
}