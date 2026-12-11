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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult GenerateDocument(int eventId, string documentType, string? layout,
            [FromServices] DocumentGenerationService documentGenerationService)
        {
            Event? eventItem = _eventRepository.GetEvent(eventId);
            if (eventItem == null) return NotFound();

            byte[] pdfBytes = documentGenerationService.GenerateDocument(eventItem, documentType, layout);
            string fileName = $"{eventItem.Title}-{documentType}.pdf";

            string result = documentGenerationService.SaveDocument(pdfBytes, fileName);

            // Hosted returns an http(s) URL; NoSave returns Base64.
            // The controller never checks the config, so switching modes needs no code change here.
            if (Uri.TryCreate(result, UriKind.Absolute, out Uri? url) &&
                (url.Scheme == Uri.UriSchemeHttp || url.Scheme == Uri.UriSchemeHttps))
            {
                ViewBag.DocumentUrl = result;
                return View("DocumentReady");
            }

            return File(Convert.FromBase64String(result), "application/pdf", fileName);
        }
    }
}
