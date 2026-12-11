using Common.Interfaces;
using Common.Models;
using Microsoft.AspNetCore.Mvc;
using Presentation.Services.DocumentGeneration;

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

        public IActionResult Details(int id)
        {
            var eventItem = _eventRepository.GetEvent(id);
            if (eventItem == null) return NotFound();
            return View(eventItem);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult GenerateDocument(int eventId, string documentType, string? layout,
            [FromServices] DocumentGenerationService documentGenerationService)
        {
            var eventItem = _eventRepository.GetEvent(eventId);   // your Task 2 method
            if (eventItem == null) return NotFound();

            byte[] pdf;
            try
            {
                pdf = documentGenerationService.GenerateDocument(eventItem, documentType, layout);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message); 
            }

            var safeTitle = string.Concat(eventItem.Title.Split(Path.GetInvalidFileNameChars()));
            var fileName = $"{safeTitle}-{documentType}{(layout != null && documentType == "poster" ? "-" + layout : "")}.pdf";

            string result = documentGenerationService.SaveDocument(pdf, fileName);

            if (result.StartsWith("http") || result.StartsWith("/"))
            {
                ViewBag.DocumentUrl = result;
                return View("DocumentReady");
            }
            return File(Convert.FromBase64String(result), "application/pdf", fileName);
        }

        [HttpGet]
        public IActionResult Create() =>
            View(new Event { Date = DateTime.Today.AddDays(7).AddHours(9) });

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Event eventItem)
        {
            if (!ModelState.IsValid) return View(eventItem);

            _eventRepository.AddEvent(eventItem);
            TempData["Message"] = "Event created.";
            return RedirectToAction(nameof(Details), new { id = eventItem.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddSession(int eventId, Session session)
        {
            if (_eventRepository.GetEvent(eventId) == null) return NotFound();

            if (session.EndTime <= session.StartTime)
                ModelState.AddModelError(nameof(Session.EndTime), "End time must be after start time.");

            if (!ModelState.IsValid)
            {
                TempData["Error"] = string.Join(" ", ModelState.Values
                    .SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                return RedirectToAction(nameof(Details), new { id = eventId });
            }

            _eventRepository.AddSession(eventId, session);
            TempData["Message"] = "Session added.";
            return RedirectToAction(nameof(Details), new { id = eventId });
        }
    }
}
