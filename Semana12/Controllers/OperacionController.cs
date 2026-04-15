using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Semana12.Controllers
{
    [Route("api/[controller]")] //  direccion 
    [ApiController]
    public class OperacionController : ControllerBase
    {
        [HttpGet]
        // solid Cada clase tiene una sola responsabilidad
        public decimal add(decimal a, decimal b) {
            return a + b;
        }
    }
}
