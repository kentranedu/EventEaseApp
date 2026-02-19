using System.Collections.Generic;
using System.Linq;
using EventEase_app.Models;

namespace EventEase_app.Services
{
    public class RegistrationRecord
    {
        public string EventId { get; set; } = string.Empty;
        public RegistrationModel Data { get; set; } = new RegistrationModel();
    }

    public class RegistrationService
    {
        private readonly List<RegistrationRecord> _records = new();

        public void Register(string eventId, RegistrationModel model)
        {
            // store a simple copy with timestamp
            model.RegisteredAt = System.DateTime.UtcNow;
            _records.Add(new RegistrationRecord { EventId = eventId, Data = model });
        }

        public IReadOnlyList<RegistrationModel> GetRegistrations(string eventId)
        {
            return _records.Where(r => r.EventId == eventId).Select(r => r.Data).ToList();
        }

        public int GetAttendanceCount(string eventId)
        {
            return _records.Count(r => r.EventId == eventId);
        }
    }
}
