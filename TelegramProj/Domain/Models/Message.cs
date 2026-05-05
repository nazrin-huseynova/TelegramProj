
using NAudio.Wave;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using TelegramProj.Domain.Enums;

using System.ComponentModel.DataAnnotations.Schema;
namespace TelegramProj.Domain.Models;

public class Message
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ToId { get; set; }
    public DateTime Time { get; set; }
    public MessageType Type { get; set; }
    public byte[]? MessageContainer { get; set; } = null;

    [ForeignKey(nameof(FromUser))]
    public Guid FromId { get; set; }
    public virtual User FromUser { get; set; }
    public Guid ChatId { get; set; }
    public Chat? Chat { get; set; }


    public Message() { }

}

