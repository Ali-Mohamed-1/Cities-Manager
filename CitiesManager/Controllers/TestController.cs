using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CitiesManager.Controllers
{
    [Route("api/[controller]")] // mandatory (will be /api/Test) ofc we can change the route as we want
    [ApiController] // mandatory
    public class TestController : ControllerBase // mandatory (ControllerBase)
    {
        [HttpGet]
        [Route("/gogo")] // can specify route for each method individually
        public string Method()
        {
            return "Hello World";
        }
    }
}
