using DotnetPractice.Models;

namespace DotnetPractice.Repositories
{
    public interface IEventRepository
    {
        IEnumerable<Event> GetAll();
        Event? GetById(int id);
        Event Create(Event ev);
        Event Update(Event ev);
        void Delete(Event ev);
    }
}
