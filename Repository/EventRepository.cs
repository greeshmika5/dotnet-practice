using DotnetPractice.Data;
using DotnetPractice.Models;

namespace DotnetPractice.Repositories
{
    public class EventRepository : IEventRepository
    {
        private readonly AppDbContext _db;

        public EventRepository(AppDbContext db)
        {
            _db = db;
        }

        public IEnumerable<Event> GetAll()
        {
            return _db.Events.ToList();
        }

        public Event? GetById(int id)
        {
            return _db.Events.Find(id);
        }

        public Event Create(Event ev)
        {
            _db.Events.Add(ev);
            _db.SaveChanges();
            return ev;
        }

        public Event Update(Event ev)
        {
            _db.SaveChanges();
            return ev;
        }

        public void Delete(Event ev)
        {
            _db.Events.Remove(ev);
            _db.SaveChanges();
        }
    }
}
