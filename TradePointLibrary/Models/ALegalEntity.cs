using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TradePointLibrary.Models
{
    public abstract class ALegalEntity : AEntity
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public abstract string INN {  get; set; }
        public string LegalAddress { get; set; }
        public IEnumerable<TradePoint> TradePoints { get; set; }
    }
}
