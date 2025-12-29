using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Database.Repository
{
    public interface IAsyncCrudable <T>  where T : AEntity
    {
        public Task<bool> CreateAsync(T entity);
        public Task<IEnumerable<T>> CreateAsync(IEnumerable<T> entity);
        public Task<T> UpdateAsync(T entity);
        public Task<bool> DeleteAsync(Guid id);
        public Task<T> GetAsync(Guid id);
        public Task<IEnumerable<T>> GetAsync();
    }
    public interface IInternalClient <T> where T : AEntity
    {
        public abstract Task<T>? GetByInternalIdAsync(string k_pp);
        public abstract T? GetByInternalId(string k_pp);
    }
}
