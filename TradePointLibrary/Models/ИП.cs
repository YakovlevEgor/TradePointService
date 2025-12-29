using Application.Service;
using NLog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using TradePointLibrary.Models;

namespace Domain.Models
{
    public class ИП : ALegalEntity
    {
        public ИП() : base() { }
        public ИП(string name, string inn, string legalAddress, string internalId, ICollection<TradePoint> tradePoints) : 
            base (name, inn, legalAddress, internalId, tradePoints) { }
        [StringLength(12, ErrorMessage = "У физического лица может быть только 12 символов")]
        [Required]
        public override string INN { get; set; }

        public override string CheckInn(string inn)
        {
            if (inn.Length == 12)
            {
                char[] chars = inn.ToCharArray();
                int[] coefficients1 = new int[11] { 3, 7, 2, 4, 10, 3, 5, 9, 4, 6, 8 };
                int[] coefficients2 = new int[10] { 7, 2, 4, 10, 3, 5, 9, 4, 6, 8 };
                int summ1 = 0;
                int summ2 = 0;
                for (int i = 0; i < chars.Length - 1; i++)
                {
                    summ1 += coefficients1[i] * (int)Char.GetNumericValue(chars[i]);
                }
                for (int i = 0; i < chars.Length - 2; i++)
                {
                    summ2 += coefficients2[i] * (int)Char.GetNumericValue(chars[i]);
                }
                int result1 = summ1 % 11 == 10 ? 0 : summ1 % 11;
                int result2 = summ2 % 11 == 10 ? 0 : summ2 % 11;
                return result1 == (int)Char.GetNumericValue(chars[11]) && result2 == (int)Char.GetNumericValue(chars[10]) ? inn
                    : null;//throw new ArgumentException($"Неправильно указан ИНН физического лица у {this.Name}. " +
                    //$"Id :{this.InternalId}");
            }
            else
            {               
                throw new ArgumentException("У физического лица может быть только 12 символов");
            }
        }
    }
}
