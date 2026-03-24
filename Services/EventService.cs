using EventEaseApp.Models;

namespace EventEaseApp.Services
{
    public interface IEventService
    {
        List<Event> GetEvents();
        Event? GetEventById(int id);
        void RegisterAttendance(int eventId, string userName);
    }

    public class EventService : IEventService
    {
        private readonly List<Event> _events;

        public EventService()
        {
            // Mock dataset
            _events = Enumerable.Range(1, 1000).Select(i => new Event
            {
                Id = i,
                Name = $"Event {i}",
                Date = DateTime.Now.AddDays(i),
                Location = "Virtual Hall"
            }).ToList();
        }

        public List<Event> GetEvents() => _events;

        public Event? GetEventById(int id) => _events.FirstOrDefault(e => e.Id == id);

        public void RegisterAttendance(int eventId, string userName)
        {
            var ev = _events.FirstOrDefault(e => e.Id == eventId);
            if (ev != null)
            {
                Console.WriteLine($"{userName} is attending {ev.Name}");
                // Later: save to database or API
            }
        }
    }
}
