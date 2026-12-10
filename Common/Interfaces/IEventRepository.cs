using Common.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Common.Interfaces
{
    public interface IEventRepository
    {
        IEnumerable<Event> GetEvents();
        Event? GetEvent(int id);
        void AddEvent(Event eventItem);
        void AddSession(int eventId, Session session);
        IEnumerable<Session> GetSessions(int eventId);
    }
}
