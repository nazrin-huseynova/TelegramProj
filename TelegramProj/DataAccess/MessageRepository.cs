using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TelegramProj.Domain.Repository;

namespace TelegramProj.DataAccess
{
    public class MessageRepository : IMessageRepository
    {
        private readonly TelegramDbContext _context;
        public MessageRepository(TelegramDbContext _context)
        {
            this._context = _context;
        }
        public Domain.Models.Message GetById(Guid id)
        {
            var query = (from c in _context.Messages
                         where c.Id == id
                         select c).FirstOrDefault();
            return query!;
        }
        public IQueryable<Domain.Models.Message> GetAll()
        {
            var query = from c in _context.Messages
                        select c;
            return query;
        }

        public IQueryable<Domain.Models.Message> GetByFilter(System.Linq.Expressions.Expression<Func<Domain.Models.Message, bool>> exp)
        {
            return _context.Messages.AsNoTracking().Where(exp);
        }
        public Domain.Models.Message? Get(System.Linq.Expressions.Expression<Func<Domain.Models.Message, bool>> exp)
        {
            return _context.Messages.AsNoTracking().FirstOrDefault(exp);
        }
        public Domain.Models.Message Add(Domain.Models.Message msg)
        {
            _context.Messages.Add(msg);
            return msg;
        }
        public Domain.Models.Message Update(Domain.Models.Message msg)
        {
            _context.Messages.Update(msg);
            return msg;

        }
        public bool Delete(Domain.Models.Message msg)
        {
            var result = _context.Messages.Where(x => x.Id == msg.Id).ExecuteDelete();
            return result > 0;
        }

        public bool SaveChanges()
        {
            int result = _context.SaveChanges();
            return result > 0;
        }
    }
}
