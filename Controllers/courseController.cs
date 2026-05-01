using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SOAPPRODUCEWEBSERVICE.Models;

namespace SOAPPRODUCEWEBSERVICE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class courseController : ControllerBase
    {
        private readonly LmsContext _context;

        public courseController(LmsContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Route("Getlist")]
        public ActionResult Getlist()
        {
            return Ok(_context.Coursemasters.ToList());
        }


        [HttpPost]
        [Route("createcourse")]
        public async Task<ActionResult> createcourse(Coursemaster course)
        {
            await _context.Coursemasters.AddAsync(course);
            await _context.SaveChangesAsync();
            return Ok(course);
        }
        [HttpPut]
        [Route("updatecourse")]

        public ActionResult updatecourse(Coursemaster coursemaster)
        {
           
            _context.Coursemasters.Update(coursemaster);
            _context.SaveChanges();
            return Ok(coursemaster);
        }
        [HttpDelete]
        [Route("deletecourse")]

        public ActionResult deletecourse(int id)
        {
            var data = _context.Coursemasters.Find(id);
            if (data == null)
            {
                return NotFound();
            }

            _context.Coursemasters.Remove(data);
            _context.SaveChanges();
            return Ok(data);
        }
    }
}
