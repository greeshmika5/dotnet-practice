using Microsoft.AspNetCore.Mvc;
using DotnetPractice.Services;
using DotnetPractice.Models;

namespace DotnetPractice.Controllers
{
    [ApiController]
    [Route("events")]
    public class EventsController : ControllerBase
    {
        private readonly IEventService _eventService;

        public EventsController(IEventService eventService)
        {
            _eventService = eventService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var events = _eventService.GetAll();
            return Ok(events);

        }

        [HttpPost]
        public IActionResult Create(Event ev)
        {
            var created = _eventService.Create(ev);
            return CreatedAtAction(nameof(GetAll), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Event updated)
        {
            var ev = _eventService.Update(id, updated);
            if (ev == null) return NotFound();
            return Ok(ev);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var success = _eventService.Delete(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}