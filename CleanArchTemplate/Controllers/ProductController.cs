using Microsoft.AspNetCore.Mvc;

namespace CleanArchTemplate.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : BaseController
    {
        [HttpPost("CreateProduct")]
        public async Task<IActionResult> CreateProduct()
        {
            return Ok();
        }
    }
}
