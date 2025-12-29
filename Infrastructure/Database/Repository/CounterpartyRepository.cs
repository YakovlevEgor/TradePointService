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
        private ARepo<TradePoint> _tradePointRepo;
        public CounterpartyRepository(TradePointContext context, ARepo<TradePoint> tradePointRepo) : base(context)
        {
            _tradePointRepo = tradePointRepo;
        }
        public async override Task<bool> CreateAsync(ALegalEntity entity)
        {
            try
            {
                if (entity.INN is not null)
                {
                    var del = GetByInternalId(entity.InternalId);
                    var tradePoint = _tradePointRepo.GetByInternalId(entity.InternalId);
                    foreach (var tp in entity.TradePoints)
                    {
                        if (_tradePointRepo.GetByInternalId(tp.InternalId) is not null)
                            entity.TradePoints.Remove(tp);
                    }
                    if (entity is not null && del is null && tradePoint is null)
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
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException.StackTrace);
            }
        }
        public override async Task<ALegalEntity>? GetAsync(Guid id)
        {
            return await table.Include(tp => tp.TradePoints).FirstOrDefaultAsync(tp => tp.Id == id);
        }
        public override async Task<IEnumerable<ALegalEntity>> GetAsync()
        {
            return await table.Include(tp => tp.TradePoints).ToListAsync();
        }
        public override ALegalEntity? GetByInternalId(string k_pp)
        {
            return table.Include(tp => tp.TradePoints)
                .FirstOrDefault(x => x.InternalId == k_pp.TrimStart());
        }
    }
}
