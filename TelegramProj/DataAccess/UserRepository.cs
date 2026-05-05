

using Microsoft.EntityFrameworkCore;
using TelegramProj.Domain.Repository;

namespace TelegramProj.DataAccess;

public class UserRepository : IUserRepository
{
    private readonly TelegramDbContext _context;
    public UserRepository(TelegramDbContext _context)
    {
        this._context = _context;
    }
    public Domain.Models.User GetById(Guid id)
    {
        var query = (from c in _context.Users
                     where c.Id == id
                     select c).FirstOrDefault();
        return query!;
    }
    public IQueryable<Domain.Models.User> GetAll()
    {
        var query = from c in _context.Users
                    select c;
        return query;
    }

    public IQueryable<Domain.Models.User> GetByFilter(System.Linq.Expressions.Expression<Func<Domain.Models.User, bool>> exp)
    {
        return _context.Users.AsNoTracking().Where(exp);
    }
    public Domain.Models.User? Get(System.Linq.Expressions.Expression<Func<Domain.Models.User, bool>> exp)
    {
        return _context.Users.AsNoTracking().FirstOrDefault(exp);
    }
    public Domain.Models.User Add(Domain.Models.User user)
    {
        _context.Users.Add(user);
        return user;
    }
    public Domain.Models.User Update(Domain.Models.User user)
    {
        _context.Users.Update(user);
        return user;

    }
    public bool Delete(Domain.Models.User user)
    {
        var result = _context.Users.Where(x => x.Id == user.Id).ExecuteDelete();
        return result > 0;
    }

    public bool SaveChanges()
    {
        int result = _context.SaveChanges();
        return result > 0;
    }
}
