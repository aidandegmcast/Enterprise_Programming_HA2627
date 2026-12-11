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

            // Hosted storage returns a URL; NoSave returns Base64
            if (result.StartsWith("http") || result.StartsWith("/"))
            {
                ViewBag.DocumentUrl = result;
                return View("DocumentReady");
            }
            return File(Convert.FromBase64String(result), "application/pdf", fileName);
        }
    }
}
