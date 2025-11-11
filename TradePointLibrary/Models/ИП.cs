using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TradePointLibrary.Models;

namespace Domain.Models
{
    public class ИП : ALegalEntity
    {
        [StringLength(12, ErrorMessage = "У физического лица может быть только 12 символов")]
        public override string INN { get; set; }
    }
}
