

using Microsoft.EntityFrameworkCore;

namespace TelegramProj.DataAccess
{
    public class ChatRepository : Domain.Repository.IChatRepository
    {
        private readonly TelegramDbContext _context;
        public ChatRepository(TelegramDbContext _context)
        {
            this._context = _context;
        }
        public Domain.Models.Chat GetById(Guid id)
        {
            var query = (from c in _context.Chats
                         where c.Id == id
                         select c).FirstOrDefault();
            return query!;
        }
        public IQueryable<Domain.Models.Chat> GetAll()
        {
            var query = from c in _context.Chats
                        select c;
            return query;
        }

        public IQueryable<Domain.Models.Chat> GetByFilter(System.Linq.Expressions.Expression<Func<Domain.Models.Chat, bool>> exp)
        {
            return _context.Chats.AsNoTracking().Where(exp);
        }
        public Domain.Models.Chat? Get(System.Linq.Expressions.Expression<Func<Domain.Models.Chat, bool>> exp)
        {
            return _context.Chats.AsNoTracking().FirstOrDefault(exp);
        }
        public Domain.Models.Chat Add(Domain.Models.Chat chat)
        {
            _context.Chats.Add(chat);
            return chat;
        }
        public Domain.Models.Chat Update(Domain.Models.Chat chat) 
        {
            _context.Chats.Update(chat);
            return chat;

        }
        public bool Delete (Domain.Models.Chat chat)
        {
            var result = _context.Chats.Where(x => x.Id == chat.Id).ExecuteDelete();
            return result > 0;
        }

        public bool SaveChanges()
        {
            int result = _context.SaveChanges();
            return result > 0;
        }
    }
}
