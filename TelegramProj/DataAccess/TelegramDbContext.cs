using Microsoft.EntityFrameworkCore;
using System;
using TelegramProj.Domain.Models;


namespace TelegramProj.DataAccess;

public  class TelegramDbContext : DbContext
{
    public DbSet<Chat> Chats {  get; set; }
    public DbSet<Message> Messages {  get; set; }
    public DbSet<User> Users {  get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Initial Catalog=TelegramDbContext;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30");
    }
}
