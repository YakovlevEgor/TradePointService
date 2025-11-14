using Application.Service;
using Domain.Models;
using Infrastructure.Database.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using TradePointLibrary.Models;

namespace TradePointService.Controllers
{
    [Route("api/[controller]")]
    public class TradePointController : Controller
    {
        private ARepo<ALegalEntity> tradePointRepo;
        private ISerializeDeserialize jsonService;
        public TradePointController(ARepo<ALegalEntity> tradePointRepo, ISerializeDeserialize jsonService)
        {
            this.tradePointRepo = tradePointRepo;
            this.jsonService = jsonService;
        }
        [HttpGet]
        [Route("GetAllTradePoints")]
        public async Task<IActionResult> GetAllTradePoints()
        {
            try
            {
                var tradePoints = await tradePointRepo.GetAsync();
                return Ok(jsonService.Serialize(tradePoints));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
