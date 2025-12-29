using Application.Service;
using Domain.Models;
using Infrastructure.Advantage.Models;
using Infrastructure.Database.Repository;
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
        private ARepo<ALegalEntity> _legalRepo;
        private ARepo<TradePoint> _tradePointRepo;
        public List<ALegalEntity> LegalEntities { get; set; }
        public ParserAdvModel(ARepo<ALegalEntity> legalRepo, ARepo<TradePoint> tradePointRepo)
        {
            _legalRepo = legalRepo;
            _tradePointRepo = tradePointRepo;
            _tradePoints = GetTradePoints();
            LegalEntities = ParseAdvTpToLegalEntity();
        }
        public IEnumerable<PP> GetTradePoints()
        {
            HttpWorker<PP> httpWorker = new HttpWorker<PP>(_baseUrl);
            var tradePoints = httpWorker.GetData<IEnumerable<PP>>().ToList().Where(x => x.Inn.Trim().Length == 10
            || x.Inn.Trim().Length == 12);
            return tradePoints;
        }
        public List<ALegalEntity> ParseAdvTpToLegalEntity()
        {
            List<ALegalEntity> legalEntities = new List<ALegalEntity>();
            foreach (var pp in _tradePoints.Where(x => x.Inn.Trim().Length == 12)) //Обработка ИП
            {
                if (_legalRepo.GetByInternalId(pp.Id.TrimStart()) is null && _tradePointRepo.GetByInternalId(pp.Id.TrimStart()) is null)
                    legalEntities.Add(ParseLegalEntity(pp, _tradePoints.Where(x => x.PP_UR == pp.Id).ToList()));
            }
            //foreach(var pp in  _tradePoints.Where(x => x.Inn.Trim().Length == 10 || x.Notes.Contains("Г"))) //Обработка Юр.лиц(ООО)
            //{
            //    if (_legalRepo.GetByInternalId(pp.Id.TrimStart()) is null && _tradePointRepo.GetByInternalId(pp.Id.TrimStart()) is null)
            //        legalEntities.Add(ParseLegalEntity(pp, _tradePoints.Where(x => x.Inn.Trim() == pp.Inn.Trim() 
            //        && !x.Notes.Contains("Г") && !x.C3.Contains("УРАЛ") && !x.C3.Contains("МЕГА") && !x.C3.Contains("КОСМ")
            //        && !x.C3.Contains("КИБ") && !x.C3.Contains("УР.Х") && !x.C3.Contains("КЛАС")).ToList()));
            //}
            return legalEntities;
        }
        private ALegalEntity ParseLegalEntity(PP legal, List<PP> tradePoints)
        {
            ALegalEntity result;
            if (legal.Inn.Trim().Length == 12)
            {
                result = new ИП(legal.Name.TrimEnd(), legal.Inn.Trim(), legal.LegalAddress.TrimEnd(), legal.Id.TrimStart(),
                    ParseTradePoint(tradePoints, legal));
            }
            else
            {
                result = new ООО(legal.Name.TrimEnd(), legal.Inn.Trim(), legal.LegalAddress.TrimEnd(), 
                    legal.Id.TrimStart(), legal.Kpp.TrimEnd(), ParseTradePoint(tradePoints, legal));
            }
            return result;
        }
        private List<TradePoint> ParseTradePoint(ICollection<PP> tp, PP legal)
        {
            List<TradePoint> points = new();
            if (tp.Count() > 0)
            {
                foreach (var pp in tp.ToList())
                {
                    if (_tradePointRepo.GetByInternalId(pp.Id.TrimEnd()) is null)
                    {
                        points.Add(new TradePoint()
                        {
                            Address = pp.Address.TrimEnd(),
                            InternalId = pp.Id.TrimStart()
                        });
                    }
                }
            }
            else
            {
                if (_tradePointRepo.GetByInternalId(legal.Id.TrimEnd()) is null)
                {
                    points.Add(new TradePoint()
                    {
                        Address = legal.Address.TrimEnd(),
                        InternalId = legal.Id.TrimStart()
                    });
                }
            }
            return points;
        }
    } 
}
