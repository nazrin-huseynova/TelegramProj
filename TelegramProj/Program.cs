using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using TelegramProj.DataAccess;
using TelegramProj.Domain.Models;

var context = new TelegramDbContext();
var unitOfWork = new EfUnitOfWork(context);
var repo = unitOfWork.UserRepository;


User? currentUser = null;


while (currentUser == null)
{
    Console.WriteLine("\n1. Register | 2. Login | 3. Exit");
    Console.Write("Choice: ");
    string choice = (Console.ReadLine() ?? "").Trim();

    if (choice == "3") return;

    Console.Write("Username: "); string uname = (Console.ReadLine() ?? "").Trim();
    Console.Write("Email: "); string email = (Console.ReadLine() ?? "").Trim();
    Console.Write("Phone: "); string phone = (Console.ReadLine() ?? "").Trim();

    var userMatch = repo.Get(u => u.Username == uname && u.Email == email && u.Phone == phone);

    if (choice == "1") 
    {
        if (repo.Get(u => u.Username == uname || u.Email == email) != null)
        {
            Console.WriteLine("[!] Already exists!"); continue;
        }
        currentUser = new User { Id = Guid.NewGuid(), Username = uname, Email = email, Phone = phone };
        repo.Add(currentUser);
        repo.SaveChanges();
        Console.WriteLine("[+] Registered successfully!");
    }
    else if (choice == "2") 
    {
        if (userMatch == null) { Console.WriteLine("[!] Wrong credentials!"); continue; }
        currentUser = userMatch;
        Console.WriteLine($"[V] Welcome, {currentUser.Username}!");
    }
}

ChatService chatService = new ChatService(repo);

await chatService.StartClient(currentUser);

while (true)
{
    Console.WriteLine($"\n--- MENU [{currentUser.Username.ToUpper()}] ---");
    Console.WriteLine("1. Show Users | 2. Go Chat | 3. Exit");
    string mainChoice = (Console.ReadLine() ?? "").Trim();

    var users = repo.GetAll().Where(u => u.Id != currentUser.Id).ToList();

    if (mainChoice == "1" || mainChoice == "2")
    {
        Console.WriteLine("\n--- System Users ---");
        for (int i = 0; i < users.Count; i++)
        {
     
            Console.WriteLine($"{i + 1}. {users[i].Username,-15}");
        }

        if (mainChoice == "2" && users.Any())
        {
            Console.Write("\nEnter index to chat: ");
            if (int.TryParse(Console.ReadLine(), out int idx) && idx > 0 && idx <= users.Count)
            {
               
                await chatService.SendMessage(currentUser, users[idx - 1]);
            }
        }
    }
    else if (mainChoice == "3") break;
}
