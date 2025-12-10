using Application.Service;
using Domain.Models;
using Infrastructure.Advantage.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TradePointLibrary.Models;

namespace Infrastructure.Advantage.Services
{
    public class ParserAdvModel
    {
        private readonly Uri _baseUrl = new Uri("http://192.168.1.222:8079/Advantage/api/Clients/all-actuall");
        private IEnumerable<PP> _tradePoints;
        public List<ALegalEntity> LegalEntities { get; set; }
        public ParserAdvModel()
        {
            _tradePoints = GetTradePoints();
            LegalEntities = ParseAdvTpToLegalEntity();
        }
        public IEnumerable<PP> GetTradePoints()
        {
            HttpWorker<PP> httpWorker = new HttpWorker<PP>(_baseUrl);
            var tradePoints = httpWorker.GetData<IEnumerable<PP>>();
            return tradePoints;
        }
        public List<ALegalEntity> ParseAdvTpToLegalEntity()
        {
            List<ALegalEntity> legalEntities = new List<ALegalEntity>();
            foreach (var pp in _tradePoints.Where(x => x.Inn.Trim().Length == 12))
            {
                if (pp.Notes.Contains("Г"))
                    legalEntities.Add(ParseLegalEntity(pp, _tradePoints.Where(x => x.PP_UR == pp.Id).ToList()));
                else legalEntities.Add(ParseLegalEntity(pp));
            }
            return legalEntities;
        }
        private ALegalEntity ParseLegalEntity(PP legal)
        {
            return new ИП()
            {
                INN = legal.Inn.Trim(),
                Name = legal.Name.TrimEnd(),
                LegalAddress = legal.LegalAddress.TrimEnd()
            };
        }
        private ALegalEntity ParseLegalEntity(PP legal, List<PP> tradePoints)
        {
            return new ИП()
            {
                INN = legal.Inn.Trim(),
                Name = legal.Name.TrimEnd(),
                LegalAddress = legal.LegalAddress.TrimEnd(),
                TradePoints = ParseTradePoint(tradePoints)
            };
        }
        private List<TradePoint> ParseTradePoint(List<PP> tp)
        {
            List<TradePoint> points = new();
            foreach (var pp in tp)
            {
                points.Add(new TradePoint()
                {
                    Address = pp.Address.TrimEnd(),
                });
            }
            return points;
        }
    } 
}
