using Microsoft.AspNetCore.Mvc;
using Spotly.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Spotly.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClassroomController : Controller
    {
        // GET: api/<ClassroomController>
        [HttpGet]
        public IActionResult Get()
        {
            return View("Classroom");
        }

        // GET api/<ClassroomController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<ClassroomController>
        [HttpPost]
        public void Post(Classroom model)
        {
            if (ModelState.IsValid)
            {
               
            }
        }

        // PUT api/<ClassroomController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<ClassroomController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
