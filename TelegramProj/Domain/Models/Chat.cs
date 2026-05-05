using TelegramProj.Domain.Enums;

namespace TelegramProj.Domain.Models;

public class Chat
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public ChatType ChatType { get; set; }
    public virtual ICollection<User> Participants { get; set; }   = new List<User>();
    public virtual ICollection<Message> MessagesHistory { get; set; } = new List<Message>();

    public Chat() { }
}
