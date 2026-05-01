using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SOAPPRODUCEWEBSERVICE.Models;

namespace SOAPPRODUCEWEBSERVICE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RulesController : ControllerBase
    {
        private readonly LmsContext _context;

        public RulesController(LmsContext context)
        {
            _context = context;
        }
    }
}
