

namespace TelegramProj.DataAccess;


public class EfUnitOfWork : Domain.Repository.IUnitOfWork
{
    private TelegramDbContext _context = new TelegramDbContext();
    public EfUnitOfWork(TelegramDbContext context)
    {
        _context = context;
    }

    public Domain.Repository.IMessageRepository MessageRepository => new MessageRepository(_context);
    public Domain.Repository.IChatRepository ChatRepository => new ChatRepository(_context);
    public Domain.Repository.IUserRepository UserRepository => new UserRepository(_context);
  
}