using Application.Interface;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace TradePointLibrary.Models
{
    /// <summary>
    /// Для указания типа юридического лица в JSON укажите поле "type" со значением "ООО" или "ИП".
    /// </summary>
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
    [JsonDerivedType(typeof(ООО), typeDiscriminator: nameof(ООО))]
    [JsonDerivedType(typeof(ИП), typeDiscriminator: nameof(ИП))]
    public abstract class ALegalEntity : AEntity, InnChecker
    {
        public ALegalEntity()
        {
        }
        public ALegalEntity(string name, string inn, string legalAddress, string internalId, ICollection<TradePoint> tradePoints)
        {
            Name = name;
            INN = CheckInn(inn);
            LegalAddress = legalAddress;
            InternalId = internalId;
            TradePoints = tradePoints;
        }
        public Guid Id { get; set; }
        public string Name { get; set; }
        public abstract string INN {  get; set; }
        public string LegalAddress { get; set; }
        [NotMapped]
        public ICollection<TradePoint> TradePoints { get; set; }
        public abstract string CheckInn (string inn);
    }
}
