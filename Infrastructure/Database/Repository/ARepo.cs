using Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TradePointLibrary.Models;

namespace Infrastructure.Database.Repository
{
    public abstract class ARepo<T> : IAsyncCrudable<T>, IInternalClient<T> where T : AEntity
    {
        protected DbSet<T> table;
        protected readonly DbContext context;
        protected ARepo(DbContext context)
        {
            this.context = context;
            this.table = this.context.Set<T>();
        }
        public async virtual Task<bool> CreateAsync(T entity)
        {
            try
            {
                if (entity is not null)
                {
                    await table.AddAsync(entity);
                    await context.SaveChangesAsync();
                    return true;
                }
                else       
                {
                    //throw new ArgumentNullException(nameof(entity), "Entity cannot be null");
                    return false;
                }
            } catch (Exception ex)
            {
                throw new Exception(ex.InnerException.StackTrace);
            }
        }
        public async Task<IEnumerable<T>> CreateAsync(IEnumerable<T> entity)
        {
            if (entity is not null && entity.Count() > 0)
            {
                foreach (var item in entity.OrderBy(x => x.InternalId))
                {
                    await CreateAsync(item);
                }
            }
            return entity;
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
        public virtual async Task<T>? GetByInternalIdAsync(string k_pp)
        {
            return await table.FirstOrDefaultAsync(x => x.InternalId == k_pp.TrimStart());
        }
        public virtual T? GetByInternalId(string k_pp)
        {
            return table.FirstOrDefault(x => x.InternalId == k_pp.TrimStart());
        }
    }
}
