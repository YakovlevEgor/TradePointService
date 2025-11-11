using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TradePointLibrary.Models;

namespace Domain.Models
{
    public class ООО : ALegalEntity
    {
        [StringLength(10, ErrorMessage = "У юридического лица может быть только 10 символов")]
        public override string INN { get; set; }
        [StringLength(9, ErrorMessage = "У юридического лица может быть только 9 символов")]
        public string KPP { get; set; }
    }
}
