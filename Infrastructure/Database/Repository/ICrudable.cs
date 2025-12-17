using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Database.Repository
{
    public interface ICrudable <T>  where T : AEntity
    {
        public Task<T> CreateAsync(T entity);
        public Task<IEnumerable<T>> CreateAsync(IEnumerable<T> entity);
        public Task<T> UpdateAsync(T entity);
        public Task<bool> DeleteAsync(Guid id);
        public Task<T> GetAsync(Guid id);
        public Task<IEnumerable<T>> GetAsync();
    }
}
