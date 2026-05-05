using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace TelegramProj.Domain.Repository
{
    public interface IRepository <T> where T : class
    {
        T GetById (Guid id);
        IQueryable<T> GetAll ();
        IQueryable<T> GetByFilter (Expression<Func<T,bool>> exp);
        T? Get(Expression<Func<T,bool>> exp);

        T Add (T entity);
        T Update(T entity);
        bool Delete (T entity);
        bool SaveChanges ();    
    }
}
