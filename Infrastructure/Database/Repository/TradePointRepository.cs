using Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Database.Repository
{
    public class TradePointRepository : ARepo<TradePoint>
    {
        public TradePointRepository(TradePointContext context) : base(context)
        {
        }
        public override TradePoint? GetByInternalId(string k_pp)
        {
            return table.FirstOrDefault(x => x.InternalId == k_pp.TrimStart());
        }
    }
}
