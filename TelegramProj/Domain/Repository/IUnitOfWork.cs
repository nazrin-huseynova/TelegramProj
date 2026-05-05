
namespace TelegramProj.Domain.Repository;


public interface IUnitOfWork
{
    public IMessageRepository MessageRepository { get; }
    public IChatRepository ChatRepository { get; }
    public IUserRepository UserRepository { get; }

}