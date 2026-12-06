using interwiev_task.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

namespace interwiev_task.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        private readonly QueueContext _sql;
        public ValuesController(QueueContext sql)
        {
            _sql = sql;
        }

        [HttpGet]
        public List<Novbe> Get()
        {
            return _sql.Novbes.ToList();
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id) 
        {
            var item = _sql.Novbes.SingleOrDefault(x => x.NovbeId == id);

            return item == null ? NotFound() : Ok(item);
        
        }

        [HttpPost]
        public IActionResult Post(Novbe novbe)
        { 
            novbe.NovbeStatusId = 1;
            novbe.NovbeCreatedat = DateTime.Now;
            _sql.Novbes.Add(novbe);
            _sql.SaveChanges();
            return Ok(novbe);
        }

        [HttpPost("next")]
        public IActionResult CallNext() {

            var waitting = _sql.Statusses.FirstOrDefault(s => s.StatusName == "Waiting");
            var serving = _sql.Statusses.FirstOrDefault(s => s.StatusName == "Serving");
            if (waitting == null || serving == null)
                return      BadRequest("Status is not defined");
            var next = _sql.Novbes.Where(x => x.NovbeStatusId == waitting.StatusId).OrderBy(x => x.NovbeCreatedat).FirstOrDefault();
            if (next == null)
                return NotFound();
            next.NovbeStatusId = serving.StatusId;
            _sql.SaveChanges();
            return Ok(new
            {
                id = next.NovbeId,
                name = next.NovbeUserName,
                createdat = next.NovbeCreatedat,
                status = serving.StatusName
            });
        }

        [HttpDelete("{id}")]

        public IActionResult Delete(int id) 
        { 
            var item = _sql.Novbes.SingleOrDefault(x => x.NovbeId == id);
            if (item == null) 
                return NotFound();
            _sql.Novbes.Remove(item);
            _sql.SaveChanges();
            return NoContent();
            
        }
    }
}
