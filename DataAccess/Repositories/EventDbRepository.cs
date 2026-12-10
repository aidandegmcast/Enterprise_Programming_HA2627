using Common.Interfaces;
using Common.Models;
using DataAccess.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Repositories
{
    public class EventDbRepository : IEventRepository
    {
        private readonly EventFlowDbContext _context;
        public EventDbRepository(EventFlowDbContext context) => _context = context;

        public IEnumerable<Event> GetEvents() => _context.Events.ToList();
        
        public Event? GetEvent(int id) => _context.Events.Include(e => e.Sessions).FirstOrDefault(e => e.Id == id);

        public void AddEvent(Event eventItem)
        {
            _context.Events.Add(eventItem);
            _context.SaveChanges();
        }

        public void AddSession(int eventId, Session session)
        {
            session.EventId = eventId;
            _context.Sessions.Add(session);
            _context.SaveChanges();
        }

        public IEnumerable<Session> GetSessions(int eventId) =>
            _context.Sessions.Where(s => s.EventId == eventId)
                             .OrderBy(s => s.StartTime).ToList();
    }
}
