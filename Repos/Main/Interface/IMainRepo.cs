using Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Repositeries.Main.Interface
{
    public interface IMainRepo<T> where T : class
    {
        Task SaveChangesAsync();
        IQueryable<T> GetAll();
        Task AddAsync(T Item);
        Task<bool> AnyAsync(Expression<Func<T, bool>> includes);
    }
}
