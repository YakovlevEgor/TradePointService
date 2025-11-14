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
    public class TradePointRepository : ARepo<ALegalEntity>
    {
        public TradePointRepository(TradePointContext context) : base(context)
        {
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
