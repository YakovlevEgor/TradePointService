using Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Database.Repository
{
    public abstract class ARepo<T> : ICrudable<T> where T : AEntity
    {
        protected DbSet<T> table;
        protected readonly DbContext context;
        protected ARepo(DbContext context)
        {
            this.context = context;
            this.table = this.context.Set<T>();
        }
        public virtual Task<T> CreateAsync(T entity)
        {
            if (entity is not null)
            {
                table.AddAsync(entity);
                context.SaveChangesAsync();
                return Task.FromResult(entity);
            }
            else
            {
                throw new ArgumentNullException(nameof(entity), "Entity cannot be null");
            }
        }

        public virtual Task<bool> DeleteAsync(Guid id)
        {
            var del = table.FirstAsync(x => x.Id == id);
            if (del != null)
            {
                context.Remove(del);
                context.SaveChangesAsync();
                return Task.FromResult(true);
            }
            else
            {
                return Task.FromResult(false);
            }
        }

        public virtual Task<T> GetAsync(Guid id)
        {
           return table.FirstAsync(x => x.Id == id);
        }

        public virtual Task<IEnumerable<T>> GetAsync()
        {
            return Task.FromResult<IEnumerable<T>>(table);
        }
        public virtual Task<T> UpdateAsync(T entity)
        {
            var del = table.FirstAsync(x => x.Id == entity.Id);
            if (del != null)
            {
                context.Update(entity);
                context.SaveChangesAsync();
                return Task.FromResult(entity);
            }
            else
            {
                throw new ArgumentNullException(nameof(entity), "Entity cannot be null");
            }
        }
    }
}
