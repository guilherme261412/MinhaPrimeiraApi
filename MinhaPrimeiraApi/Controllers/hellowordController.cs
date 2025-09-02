using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MinhaPrimeiraApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class hellowordController : ControllerBase
    {
        [HttpGet]
        public IActionResult Gat() {
            return Ok("Minha Primeira Api Hello Word");
        }
    }
}