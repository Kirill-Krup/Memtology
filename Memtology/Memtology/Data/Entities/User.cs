using Microsoft.AspNetCore.Identity;

namespace Memtology.Data.Entities;

public class User : IdentityUser<Guid>
{
    public string DisplayName { get; set; } = "";
    public List<UserMemeCollection> Collections { get; set; } = new();
}