using Application.Service;
using Domain.Models;
using Infrastructure.Database.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using TradePointLibrary.Models;
using NLog;
using Infrastructure.Advantage.Services;

namespace TradePointService.Controllers
{
    [Route("api/[controller]")]
    public class CounterpartyController : Controller
    {
        private ARepo<ALegalEntity> _legalRepo;
        private ARepo<TradePoint> _tradePointRepo;
        private ISerializeDeserialize jsonService;
        private NLog.ILogger logger; 
        public CounterpartyController(ARepo<ALegalEntity> legalRepo,
            ARepo<TradePoint> tradePointRepo,ISerializeDeserialize jsonService)
        {
            this.logger = LogManager.GetCurrentClassLogger();
            this.logger.Debug($"{nameof(CounterpartyController)} init");
            this._legalRepo = legalRepo;
            this._tradePointRepo = tradePointRepo;
            this.jsonService = jsonService;
        }
        [HttpGet]
        [Route("GetCounterpartyById")]
        public async Task<IActionResult> GetCounterpartyById(Guid id)
        {
            try
            {
                var counterparty = await _legalRepo.GetAsync(id);
                return Ok(jsonService.Serialize(counterparty));
            }
            catch (Exception ex)
            {
                logger.Error(ex.Message);
                return BadRequest(ex.Message);
            }
        }
        [HttpGet]
        [Route("GetAllCounterparties")]
        public async Task<IActionResult> GetAllCounterparties()
        {
            try
            {
                var tradePoints = await _legalRepo.GetAsync();
                return Ok(jsonService.Serialize(tradePoints));
            }
            catch (Exception ex)
            {
                logger.Error(ex.Message);
                return BadRequest(ex.Message);
            }
        }
        [HttpPost]
        public async Task<IActionResult> CreateCounterparty([FromBody] ALegalEntity legalEntity)
        {
            try
            {
                var result = await _legalRepo.CreateAsync(legalEntity);
                return Ok(jsonService.Serialize(result));
            }
            catch (Exception ex)
            {
                logger.Error(ex.Message);
                return BadRequest(ex.Message);
            }
        }
        [HttpGet]
        public async Task<IActionResult> GetTradePointsFromAdv()
        {
            try
            {
                ParserAdvModel parserAdvModel = new(_legalRepo, _tradePointRepo);
                var models = parserAdvModel.LegalEntities;
                await _legalRepo.CreateAsync(models);
                return Ok(jsonService.Serialize(models));
            } catch (Exception ex)
            {
                logger.Error(ex.Message);
                return BadRequest(ex.Message);
            }
        }
    }
}
