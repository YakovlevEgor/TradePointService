using Domain.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TradePointLibrary.Models;

namespace Domain.Models
{
    /// <summary>
    /// Представляет из себя пару ключ-значение в которую передается Guid ALegalEntity и Guid Торговой точки
    /// </summary>
    public class ALegalEntityTradePoint
    {
        public Guid Id { get; set; }
        public Guid ALegalId { get; set; }
        public Guid TradePointId { get; set; }
        public virtual ALegalEntity ALegal { get; set; }
        public virtual TradePoint TradePoint { get; set; }
    }
}
