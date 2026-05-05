using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TelegramProj.Domain.Models;

namespace TelegramProj.Mapping;

public class MessageMap : IEntityTypeConfiguration<Message>
{
    public void Configure(EntityTypeBuilder<Message> builder)
    {
        
        builder.ToTable("Messages");
        builder.HasKey(m => m.Id);

     
        builder.Property(m => m.Id)
               .ValueGeneratedNever();

        builder.Property(m => m.Time)
               .IsRequired();

        builder.Property(m => m.Type)
               .IsRequired();

        builder.Property(m => m.MessageContainer)
               .IsRequired(false);

          builder.HasOne(m => m.Chat)
               .WithMany(c => c.MessagesHistory)
               .HasForeignKey(m => m.ChatId)
               .IsRequired()
               .OnDelete(DeleteBehavior.Cascade);

         builder.HasOne(m => m.FromUser)
               .WithMany()
               .HasForeignKey(m => m.FromId)
               .IsRequired()
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(m => m.ChatId);
        builder.HasIndex(m => m.FromId);
        builder.HasIndex(m => m.Time); 
    }
}
