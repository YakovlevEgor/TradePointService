using System;
using System.Collections.Generic;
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
        public Guid LegalId { get; set; }
        public string Address { get; set; }
        [ForeignKey("LegalId")]
        [JsonIgnore]
        public virtual ALegalEntity LegalEntity { get; set; }

    }
}
