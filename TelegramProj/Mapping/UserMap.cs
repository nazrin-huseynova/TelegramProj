using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TelegramProj.Domain.Models;

namespace TelegramProj.Mapping;

public class UserMap : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
      
        builder.ToTable("Users");
        builder.HasKey(u => u.Id);

        builder.Property(u => u.Id)
               .ValueGeneratedNever();

   
        builder.Property(u => u.Username)
               .IsRequired()
               .HasMaxLength(50);

        builder.Property(u => u.Email)
               .HasMaxLength(100);

        builder.Property(u => u.Phone)
               .HasMaxLength(20);

         builder.HasIndex(u => u.Username).IsUnique();
        builder.HasIndex(u => u.Email).IsUnique().HasFilter("[Email] IS NOT NULL");
        builder.HasIndex(u => u.Phone).IsUnique().HasFilter("[Phone] IS NOT NULL");

        builder.HasMany(u => u.Chats)
               .WithMany(c => c.Participants)
               .UsingEntity<Dictionary<string, object>>(
                   "ChatParticipants", 
                   j => j.HasOne<Chat>().WithMany().HasForeignKey("ChatId").OnDelete(DeleteBehavior.Cascade),
                   j => j.HasOne<User>().WithMany().HasForeignKey("UserId").OnDelete(DeleteBehavior.Cascade)
               );
    }
}
