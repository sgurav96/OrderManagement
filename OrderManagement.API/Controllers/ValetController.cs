using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrderManagement.Data.EntitiesNew;

namespace OrderManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValetController(ValetProductionContext valetProductionContext) : ControllerBase
    {      

        [HttpGet(Name = "GetValet")]
        public async Task<IActionResult> GetValet()
        {
            // Implementation for getting valet information
            var model = valetProductionContext.ValidationStickers.ToList();
            return Ok(model);
        }
    }
}
