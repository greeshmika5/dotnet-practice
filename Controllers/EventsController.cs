using Microsoft.AspNetCore.Mvc;
using DotnetPractice.Data;
using DotnetPractice.Models;
using System.Data.Common;

namespace DotnetPractice.Controllers
{
    [ApiController]
    [Route("events")]
    public class EventsController : ControllerBase
    {
        private readonly AppDbContext _db;

        public EventsController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IEnumerable<Event> GetAll()
        {
            return _db.Events.ToList();
        }

        [HttpPost]
        public IActionResult Create(Event @event)
        {
            _db.Events.Add(@event);
            _db.SaveChanges();
            return Ok(@event);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Event updated)
        {
            var @event = _db.Events.Find(id);
            if (@event == null) return NotFound();

            @event.Name = updated.Name;
            @event.Description = updated.Description;
            @event.Active = updated.Active;
            @event.CreatedAt = updated.CreatedAt;
            _db.SaveChanges();
            return Ok(@event);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var @event = _db.Events.Find(id);
            if (@event == null) return NotFound();

            _db.Events.Remove(@event);
            _db.SaveChanges();
            return Ok();
        }
    }
}