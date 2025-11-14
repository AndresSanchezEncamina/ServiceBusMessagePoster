using Microsoft.AspNetCore.Mvc;
using System.Web.Http;

namespace ServiceBusMessagePoster.Controllers
{
    [ApiController]
    [System.Web.Http.Route("api/[controller]")]
    public class ExtractorController : ApiController
    {
        [System.Web.Http.HttpPost]
        public IHttpActionResult Post()
        {
            return Ok();
        }
    }
}
