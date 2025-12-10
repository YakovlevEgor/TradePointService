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
        [Required]
        public List<Guid> LegalId { get; set; }
        public string Address { get; set; }
        [ForeignKey("LegalId")]
        [JsonIgnore]
        public virtual List<ALegalEntity> LegalEntity { get; set; }

    }
}
