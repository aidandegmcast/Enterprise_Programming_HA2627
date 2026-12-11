using Common.Models;
using DataAccess.Context;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Seed
{
    public static class DbSeeder
    {
        public static void Seed(EventFlowDbContext context)
        {
            if (context.Events.Any()) return;

            context.Events.AddRange(
                new Event
                {
                    Title = "Malta Tech Summit 2027",
                    Description = "A one-day conference on cloud, AI and modern software engineering with local and international speakers.",
                    Date = new DateTime(2027, 3, 18, 9, 0, 0),
                    Venue = "Mediterranean Conference Centre, Valletta",
                    Category = "Conference",
                    Organiser = "EventFlow Events Ltd",
                    TicketPrice = 49.00m,
                    Capacity = 300,
                    Sessions = new List<Session>
                    {
                        new Session { Title = "Opening Keynote: Software in 2030", Speaker = "Dr Maria Camilleri", StartTime = new DateTime(2027,3,18,9,30,0),  EndTime = new DateTime(2027,3,18,10,30,0), Room = "Main Hall" },
                        new Session { Title = "Clean Architecture in .NET",        Speaker = "Mark Borg",          StartTime = new DateTime(2027,3,18,10,45,0), EndTime = new DateTime(2027,3,18,11,45,0), Room = "Room A" },
                        new Session { Title = "Deploying to the Cloud",            Speaker = "Sarah Vella",        StartTime = new DateTime(2027,3,18,12,0,0),  EndTime = new DateTime(2027,3,18,13,0,0),  Room = "Room B" },
                        new Session { Title = "Panel: AI in the Workplace",        Speaker = "Various",            StartTime = new DateTime(2027,3,18,14,0,0),  EndTime = new DateTime(2027,3,18,15,0,0),  Room = "Main Hall" }
                    }
                },
                new Event
                {
                    Title = "Design Patterns Workshop",
                    Description = "Hands-on workshop covering Factory, Strategy and Dependency Injection in real ASP.NET Core projects.",
                    Date = new DateTime(2027, 4, 10, 14, 0, 0),
                    Venue = "MCAST IICT, Paola",
                    Category = "Workshop",
                    Organiser = "MCAST Software Society",
                    TicketPrice = 15.00m,
                    Capacity = 40,
                    Sessions = new List<Session>
                    {
                        new Session { Title = "Factory Pattern Lab",  Speaker = "John Farrugia", StartTime = new DateTime(2027,4,10,14,0,0),  EndTime = new DateTime(2027,4,10,15,30,0), Room = "Lab 3" },
                        new Session { Title = "Strategy Pattern Lab", Speaker = "Anna Zammit",   StartTime = new DateTime(2027,4,10,15,45,0), EndTime = new DateTime(2027,4,10,17,15,0), Room = "Lab 3" }
                    }
                },
                new Event
                {
                    Title = "Startup Funding Seminar",
                    Description = "An evening seminar on grants, angel investment and pitching for early-stage founders.",
                    Date = new DateTime(2027, 5, 6, 18, 30, 0),
                    Venue = "The Hub, Sliema",
                    Category = "Seminar",
                    Organiser = "Malta Enterprise Network",
                    TicketPrice = 0.00m,
                    Capacity = 80
                });

            context.SaveChanges();
        }
    }
}
