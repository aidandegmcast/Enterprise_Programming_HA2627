using Common.Models;
using DataAccess.Context;
using System;
using System.Collections.Generic;
using System.Linq;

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
                    Title = "Intro to Machine Learning with Python",
                    Description = "A beginner-friendly workshop on the core ideas behind machine learning, from cleaning data to training and evaluating your first models with pandas and scikit-learn.",
                    Date = new DateTime(2027, 1, 23, 10, 0, 0),
                    Venue = "University of Malta, Msida",
                    Category = "Workshop",
                    Organiser = "UM Computing Society",
                    TicketPrice = 20.00m,
                    Capacity = 35,
                    Sessions = new List<Session>
                    {
                        new Session { Title = "Data Wrangling with pandas", Speaker = "Dr Karl Pace", StartTime = new DateTime(2027, 1, 23, 10, 0, 0), EndTime = new DateTime(2027, 1, 23, 11, 30, 0), Room = "Computer Lab 2" },
                        new Session { Title = "Your First Model with scikit-learn", Speaker = "Dr Karl Pace", StartTime = new DateTime(2027, 1, 23, 11, 45, 0), EndTime = new DateTime(2027, 1, 23, 13, 0, 0), Room = "Computer Lab 2" },
                        new Session { Title = "Evaluating Models and Avoiding Overfitting", Speaker = "Maria Fenech", StartTime = new DateTime(2027, 1, 23, 14, 0, 0), EndTime = new DateTime(2027, 1, 23, 15, 30, 0), Room = "Computer Lab 2" }
                    }
                },
                new Event
                {
                    Title = "Gozo Digital Innovation Day",
                    Description = "A conference showcasing digital projects from Gozitan businesses, covering e-commerce, smart tourism and remote work, with a startup showcase in the afternoon.",
                    Date = new DateTime(2027, 2, 20, 9, 30, 0),
                    Venue = "Gozo Innovation Hub, Xewkija",
                    Category = "Conference",
                    Organiser = "Gozo Business Chamber",
                    TicketPrice = 25.00m,
                    Capacity = 150,
                    Sessions = new List<Session>
                    {
                        new Session { Title = "Welcome and Opening Address", Speaker = "Joseph Attard", StartTime = new DateTime(2027, 2, 20, 9, 30, 0), EndTime = new DateTime(2027, 2, 20, 10, 0, 0), Room = "Main Hall" },
                        new Session { Title = "Smart Tourism: Data-Driven Visitor Experiences", Speaker = "Dr Elaine Mifsud", StartTime = new DateTime(2027, 2, 20, 10, 15, 0), EndTime = new DateTime(2027, 2, 20, 11, 15, 0), Room = "Main Hall" },
                        new Session { Title = "E-commerce for Small Island Businesses", Speaker = "Ryan Buttigieg", StartTime = new DateTime(2027, 2, 20, 11, 30, 0), EndTime = new DateTime(2027, 2, 20, 12, 30, 0), Room = "Seminar Room" },
                        new Session { Title = "Remote Work from Gozo: Infrastructure and Opportunity", Speaker = "Nicole Galea", StartTime = new DateTime(2027, 2, 20, 13, 30, 0), EndTime = new DateTime(2027, 2, 20, 14, 30, 0), Room = "Seminar Room" },
                        new Session { Title = "Startup Showcase", Speaker = "Various", StartTime = new DateTime(2027, 2, 20, 14, 45, 0), EndTime = new DateTime(2027, 2, 20, 16, 0, 0), Room = "Main Hall" }
                    }
                },
                new Event
                {
                    Title = "Malta Tech Summit 2027",
                    Description = "A one-day conference on cloud, AI and modern software engineering, bringing together local developers, CTOs and international speakers for talks, panels and networking.",
                    Date = new DateTime(2027, 3, 18, 9, 0, 0),
                    Venue = "Mediterranean Conference Centre, Valletta",
                    Category = "Conference",
                    Organiser = "EventFlow Events Ltd",
                    TicketPrice = 49.00m,
                    Capacity = 300,
                    Sessions = new List<Session>
                    {
                        new Session { Title = "Opening Keynote: Software in 2030", Speaker = "Dr Maria Camilleri", StartTime = new DateTime(2027, 3, 18, 9, 30, 0), EndTime = new DateTime(2027, 3, 18, 10, 30, 0), Room = "Main Hall" },
                        new Session { Title = "Clean Architecture in .NET", Speaker = "Mark Borg", StartTime = new DateTime(2027, 3, 18, 10, 45, 0), EndTime = new DateTime(2027, 3, 18, 11, 45, 0), Room = "Room A" },
                        new Session { Title = "Serverless on Azure: Lessons from Production", Speaker = "Sarah Vella", StartTime = new DateTime(2027, 3, 18, 10, 45, 0), EndTime = new DateTime(2027, 3, 18, 11, 45, 0), Room = "Room B" },
                        new Session { Title = "Building Reliable APIs with ASP.NET Core", Speaker = "Luke Grech", StartTime = new DateTime(2027, 3, 18, 12, 0, 0), EndTime = new DateTime(2027, 3, 18, 13, 0, 0), Room = "Room A" },
                        new Session { Title = "Data Privacy and GDPR for Developers", Speaker = "Dr Rebecca Azzopardi", StartTime = new DateTime(2027, 3, 18, 12, 0, 0), EndTime = new DateTime(2027, 3, 18, 13, 0, 0), Room = "Room B" },
                        new Session { Title = "Panel: AI in the Workplace", Speaker = "Various", StartTime = new DateTime(2027, 3, 18, 14, 0, 0), EndTime = new DateTime(2027, 3, 18, 15, 0, 0), Room = "Main Hall" },
                        new Session { Title = "Closing Keynote: Shipping Software that Lasts", Speaker = "Prof. Daniel Spiteri", StartTime = new DateTime(2027, 3, 18, 15, 15, 0), EndTime = new DateTime(2027, 3, 18, 16, 0, 0), Room = "Main Hall" }
                    }
                },
                new Event
                {
                    Title = "Design Patterns Workshop",
                    Description = "A hands-on afternoon covering the Factory, Strategy and Repository patterns, plus Dependency Injection, applied to real ASP.NET Core MVC projects. Bring a laptop with Visual Studio installed.",
                    Date = new DateTime(2027, 4, 10, 14, 0, 0),
                    Venue = "MCAST IICT, Paola",
                    Category = "Workshop",
                    Organiser = "MCAST Software Society",
                    TicketPrice = 15.00m,
                    Capacity = 40,
                    Sessions = new List<Session>
                    {
                        new Session { Title = "Factory Pattern Lab", Speaker = "John Farrugia", StartTime = new DateTime(2027, 4, 10, 14, 0, 0), EndTime = new DateTime(2027, 4, 10, 15, 15, 0), Room = "Lab 3" },
                        new Session { Title = "Strategy Pattern Lab", Speaker = "Anna Zammit", StartTime = new DateTime(2027, 4, 10, 15, 30, 0), EndTime = new DateTime(2027, 4, 10, 16, 45, 0), Room = "Lab 3" },
                        new Session { Title = "Repository Pattern and Dependency Injection", Speaker = "Kurt Micallef", StartTime = new DateTime(2027, 4, 10, 17, 0, 0), EndTime = new DateTime(2027, 4, 10, 18, 0, 0), Room = "Lab 3" }
                    }
                },
                new Event
                {
                    Title = "Flutter & Mobile Dev Meetup",
                    Description = "A practical workshop on building cross-platform mobile apps with Flutter, covering state management, local storage and publishing to the app stores.",
                    Date = new DateTime(2027, 4, 24, 13, 0, 0),
                    Venue = "Microsoft Innovation Centre, Skyparks, Luqa",
                    Category = "Workshop",
                    Organiser = "Malta Mobile Developers",
                    TicketPrice = 10.00m,
                    Capacity = 50,
                    Sessions = new List<Session>
                    {
                        new Session { Title = "Flutter Widgets and Layouts Crash Course", Speaker = "Jake Portelli", StartTime = new DateTime(2027, 4, 24, 13, 0, 0), EndTime = new DateTime(2027, 4, 24, 14, 15, 0), Room = "Training Room 1" },
                        new Session { Title = "State Management with Provider and Riverpod", Speaker = "Rachel Bonello", StartTime = new DateTime(2027, 4, 24, 14, 30, 0), EndTime = new DateTime(2027, 4, 24, 15, 45, 0), Room = "Training Room 1" },
                        new Session { Title = "Persisting Data with SQLite and Hive", Speaker = "Jake Portelli", StartTime = new DateTime(2027, 4, 24, 16, 0, 0), EndTime = new DateTime(2027, 4, 24, 17, 0, 0), Room = "Training Room 2" },
                        new Session { Title = "Publishing to Google Play and the App Store", Speaker = "Sean Calleja", StartTime = new DateTime(2027, 4, 24, 17, 15, 0), EndTime = new DateTime(2027, 4, 24, 18, 0, 0), Room = "Training Room 1" }
                    }
                },
                new Event
                {
                    Title = "Startup Funding Seminar",
                    Description = "An evening seminar on grants, angel investment and pitching for early-stage founders, followed by a Q&A with local investors.",
                    Date = new DateTime(2027, 5, 6, 18, 30, 0),
                    Venue = "The Hub, Sliema",
                    Category = "Seminar",
                    Organiser = "Malta Enterprise Network",
                    TicketPrice = 0.00m,
                    Capacity = 80,
                    Sessions = new List<Session>
                    {
                        new Session { Title = "Grants and Schemes for Maltese Startups", Speaker = "Claire Debono", StartTime = new DateTime(2027, 5, 6, 18, 30, 0), EndTime = new DateTime(2027, 5, 6, 19, 15, 0), Room = "Auditorium" },
                        new Session { Title = "What Angel Investors Look For", Speaker = "Matthew Cassar", StartTime = new DateTime(2027, 5, 6, 19, 15, 0), EndTime = new DateTime(2027, 5, 6, 20, 0, 0), Room = "Auditorium" },
                        new Session { Title = "Investor Q&A", Speaker = "Various", StartTime = new DateTime(2027, 5, 6, 20, 15, 0), EndTime = new DateTime(2027, 5, 6, 21, 0, 0), Room = "Auditorium" }
                    }
                },
                new Event
                {
                    Title = "Cybersecurity Awareness Evening",
                    Description = "A free evening seminar for small business owners on phishing, password hygiene, ransomware and the practical steps that stop most attacks.",
                    Date = new DateTime(2027, 6, 3, 18, 0, 0),
                    Venue = "Malta Chamber of Commerce, Valletta",
                    Category = "Seminar",
                    Organiser = "Cyber Security Malta",
                    TicketPrice = 0.00m,
                    Capacity = 120,
                    Sessions = new List<Session>
                    {
                        new Session { Title = "Spotting Phishing Before It Spots You", Speaker = "Daniel Zahra", StartTime = new DateTime(2027, 6, 3, 18, 0, 0), EndTime = new DateTime(2027, 6, 3, 18, 45, 0), Room = "Exchange Hall" },
                        new Session { Title = "Ransomware: A Real Maltese Case Study", Speaker = "Christine Vassallo", StartTime = new DateTime(2027, 6, 3, 18, 45, 0), EndTime = new DateTime(2027, 6, 3, 19, 30, 0), Room = "Exchange Hall" },
                        new Session { Title = "Five Security Wins for Small Businesses", Speaker = "Daniel Zahra", StartTime = new DateTime(2027, 6, 3, 19, 45, 0), EndTime = new DateTime(2027, 6, 3, 20, 30, 0), Room = "Exchange Hall" }
                    }
                },
                new Event
                {
                    Title = "iGaming & FinTech Forum Malta",
                    Description = "A full-day conference on technology, regulation and talent in Malta's iGaming and FinTech sectors, featuring industry leaders, regulators and a careers fair.",
                    Date = new DateTime(2027, 7, 8, 9, 0, 0),
                    Venue = "Hilton Malta, St Julian's",
                    Category = "Conference",
                    Organiser = "Malta FinTech Association",
                    TicketPrice = 75.00m,
                    Capacity = 400,
                    Sessions = new List<Session>
                    {
                        new Session { Title = "Keynote: The Next Decade of Digital Finance", Speaker = "Dr Andrew Sammut", StartTime = new DateTime(2027, 7, 8, 9, 15, 0), EndTime = new DateTime(2027, 7, 8, 10, 0, 0), Room = "Grand Ballroom" },
                        new Session { Title = "Regulation Update: MGA and MFSA in 2027", Speaker = "Lisa Ellul", StartTime = new DateTime(2027, 7, 8, 10, 15, 0), EndTime = new DateTime(2027, 7, 8, 11, 15, 0), Room = "Grand Ballroom" },
                        new Session { Title = "Scaling Real-Time Platforms to Millions of Users", Speaker = "Thomas Agius", StartTime = new DateTime(2027, 7, 8, 10, 15, 0), EndTime = new DateTime(2027, 7, 8, 11, 15, 0), Room = "Mistral Suite" },
                        new Session { Title = "Payments, Open Banking and Crypto Compliance", Speaker = "Francesca Borg Olivier", StartTime = new DateTime(2027, 7, 8, 11, 30, 0), EndTime = new DateTime(2027, 7, 8, 12, 30, 0), Room = "Mistral Suite" },
                        new Session { Title = "Responsible Gaming through Data Science", Speaker = "Dr Simon Tanti", StartTime = new DateTime(2027, 7, 8, 13, 30, 0), EndTime = new DateTime(2027, 7, 8, 14, 30, 0), Room = "Grand Ballroom" },
                        new Session { Title = "Panel: Attracting and Keeping Tech Talent", Speaker = "Various", StartTime = new DateTime(2027, 7, 8, 14, 45, 0), EndTime = new DateTime(2027, 7, 8, 15, 45, 0), Room = "Grand Ballroom" }
                    }
                });

            context.SaveChanges();
        }
    }
}