using Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Repositeries.Main.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Repositeries.Main
{
    public class MainRepo<T>(AppDbContext context) : IMainRepo<T> where T : class
    {

        public async Task SaveChangesAsync()
        {
            await context.SaveChangesAsync();
        }
        public async Task AddAsync(T entity)
        {


            await context.Set<T>().AddAsync(entity);

        }
        

        public IQueryable<T> GetAll()
        {
            var query = context.Set<T>();
            return query.AsQueryable();

        }



       


        public async Task<bool> AnyAsync(Expression<Func<T, bool>> includes)
        {
            return await context.Set<T>().AnyAsync(includes);
        }
        


    }
}
