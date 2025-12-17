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
    public class CounterpartyRepository : ARepo<ALegalEntity>
    {
        public CounterpartyRepository(TradePointContext context) : base(context)
        {
        }
        public override Task<ALegalEntity> CreateAsync(ALegalEntity entity)
        {
            entity.INN = entity.CheckInn(entity.INN);
            return base.CreateAsync(entity);
        }
        public override async Task<ALegalEntity> GetAsync(Guid id)
        {
            return await table.Include(tp => tp.TradePoints).FirstAsync(tp => tp.Id == id);
        }
        public override async Task<IEnumerable<ALegalEntity>> GetAsync()
        {
            return await table.Include(tp => tp.TradePoints).ToListAsync();
        }
    }
}
