using DotnetPractice.Models;
using DotnetPractice.Repositories;

namespace DotnetPractice.Services
{
    public class EventService : IEventService
    {
        private readonly IEventRepository _repo;

        public EventService(IEventRepository repo)
        {
            _repo = repo;
        }

        public IEnumerable<Event> GetAll()
        {
            return _repo.GetAll();
        }

        public Event Create(Event ev)
        {
            return _repo.Create(ev);
        }

        public Event? Update(int id, Event updated)
        {
            var existing = _repo.GetById(id);
            if (existing == null) return null;

            existing.Name = updated.Name;
            existing.Description = updated.Description;
            existing.Active = updated.Active;
            existing.CreatedAt = updated.CreatedAt;

            return _repo.Update(existing);
        }

        public bool Delete(int id)
        {
            var ev = _repo.GetById(id);
            if (ev == null) return false;

            _repo.Delete(ev);
            return true;
        }
    }
}
