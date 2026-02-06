using DotnetPractice.Models;

namespace DotnetPractice.Services
{
    public interface IEventService
    {
        IEnumerable<Event> GetAll();
        Event Create(Event ev);
        Event? Update(int id, Event updated);
        bool Delete(int id);
    }
}
