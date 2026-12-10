using Common.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers
{
    public class EventsController : Controller
    {
        private readonly IEventRepository _eventRepository;
        
        public EventsController(IEventRepository eventRepository)
        {
            _eventRepository = eventRepository;
        }

        public IActionResult Index() => View(_eventRepository.GetEvents());
    }
}
