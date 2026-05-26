using DbOperationsWithEfCore.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DbOperationsWithEfCore.Controllers
{
   
    [Route("api/[controller]")]
   
    public class CurrencyTypeController : ControllerBase
    {
        private readonly AppDbContext context;

        public CurrencyTypeController(AppDbContext context )
        {
            this.context = context;
        }
        [HttpGet]
        public IActionResult GetAllCurrencyType()
        {
            var result = context.CurrencyTypes.ToList();
            return Ok(result);
        }
    }
}
