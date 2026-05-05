using PhoneNumbers;
using System.Text.Json.Nodes;
using TelegramProj.Domain.Enums;

namespace TelegramProj.Domain.Models;

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string? Name { get; set; }
    public string? Surname { get; set; }
    public string? Username { get; set; }
    public string? CurrentPassword { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public DateOnly? BirthDay { get; set; }
    public virtual ICollection<Chat> Chats { get; set; }= new List<Chat>();
}
