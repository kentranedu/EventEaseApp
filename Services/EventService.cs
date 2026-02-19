using System;
using System.Collections.Generic;
using System.Linq;

namespace EventEase_app.Services
{
    public class EventModel
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public DateTime Date { get; set; }
        public string Location { get; set; }

        public EventModel(string id, string name, DateTime date, string location)
        {
            Id = id;
            Name = name;
            Date = date;
            Location = location;
        }
    }

    public class EventService
    {
        private readonly List<EventModel> _events;

        public EventService()
        {
            _events = new List<EventModel>
            {
                new EventModel("1", "Board Meeting", DateTime.Now.AddDays(5).AddHours(9), "Conference Room A"),
                new EventModel("2", "Networking Lunch", DateTime.Now.AddDays(10).AddHours(12), "Main Dining Hall"),
                new EventModel("3", "Product Launch", DateTime.Now.AddDays(20).AddHours(18), "Grand Ballroom")
            };
        }

        public IReadOnlyList<EventModel> GetAll() => _events.AsReadOnly();

        public EventModel? GetById(string id) => _events.FirstOrDefault(e => e.Id == id);
    }
}
