using Application.Service;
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
        public ООО() : base() { }
        public ООО(string name, string inn, string legalAddress, string internalId, string kpp, ICollection<TradePoint> tradePoints) : 
            base (name, inn, legalAddress, internalId, tradePoints)
        {
            KPP = kpp;
        }

        [StringLength(10, ErrorMessage = "У юридического лица может быть только 10 символов")]
        public override string INN { get; set; }
        [StringLength(9, ErrorMessage = "У юридического лица может быть только 9 символов")]
        public string KPP { get; set; }

        public override string CheckInn(string inn)
        { 
            if (inn.Length == 10)
            {
                char[] chars = inn.ToCharArray();
                int[] coefficients = new int[9] { 2, 4, 10, 3, 5, 9, 4, 6, 8 };
                int summ = 0;
                for (int i = 0; i < chars.Length - 1; i++)
                {
                    summ += coefficients[i] * (int)Char.GetNumericValue(chars[i]);
                }
                int result = summ % 11 == 10 ? 0 : summ % 11;
                return result == (int)Char.GetNumericValue(chars[9]) ? inn
                    : null;//throw new ArgumentException($"Неправильно указан ИНН юридического лица у {this.Name}." +
                    //$"Id :{this.InternalId}");
            }
            else
            {
                return null;
                //throw new ArgumentException($"У юридического лица может быть только 10 символов " +
                //    $"у {this.Name}. Id :{this.InternalId}");
            }
        }
    }
}

