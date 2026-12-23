using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Miroli.Api.Controllers
{
    //https://api.miroli.tech/tests/run

    [Route("api/tests")]
    [ApiController]
    public class TestController : ControllerBase
    {
        [HttpGet("run")]
        public string Test2()
        {            
            return "1477";
        }
    }
}
