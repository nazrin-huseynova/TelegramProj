using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TelegramProj.Domain.Models;

namespace TelegramProj.Mapping;

public class ChatMap : IEntityTypeConfiguration<Chat>
{
    public void Configure(EntityTypeBuilder<Chat> builder)
    {
        builder.ToTable("Chats");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
               .ValueGeneratedNever();

        builder.Property(c => c.ChatType)
               .IsRequired();

     
        builder.HasMany(c => c.Participants)
               .WithMany(u => u.Chats)
               .UsingEntity<Dictionary<string, object>>(
                   "ChatParticipants", 
                   j => j.HasOne<User>()
                         .WithMany()
                         .HasForeignKey("UserId")
                         .OnDelete(DeleteBehavior.Cascade), 
                   j => j.HasOne<Chat>()
                         .WithMany()
                         .HasForeignKey("ChatId")
                         .OnDelete(DeleteBehavior.Cascade)  
               );

        builder.HasMany(c => c.MessagesHistory)
               .WithOne(m => m.Chat)
               .HasForeignKey(m => m.ChatId)
               .IsRequired() 
               .OnDelete(DeleteBehavior.Cascade); 

       
        builder.HasIndex(c => c.ChatType);
    }
}
