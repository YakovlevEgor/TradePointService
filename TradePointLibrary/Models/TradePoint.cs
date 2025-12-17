using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using TradePointLibrary.Models;

namespace Domain.Models
{
    public class TradePoint : AEntity
    {
        public string Address { get; set; }
        public string? InternalId { get; set; }
        [JsonIgnore]
        public virtual ICollection<ALegalEntity> LegalEntities { get; set; }
    }
}
