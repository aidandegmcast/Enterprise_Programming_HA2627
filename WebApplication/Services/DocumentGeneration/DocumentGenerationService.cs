using Common.Models;
using Microsoft.Extensions.DependencyInjection;   // needed for [FromKeyedServices]
using Presentation.Services.DocumentStorage;
using Presentation.Services.PosterLayouts;

namespace Presentation.Services.DocumentGeneration
{
    public class DocumentGenerationService
    {
        private readonly IDocumentStorage _documentStorage;
        private readonly EventDocumentFactory _documentFactory;
        private readonly IPosterLayoutStrategy _professionalLayout;
        private readonly IPosterLayoutStrategy _minimalLayout;
        private readonly IPosterLayoutStrategy _conferenceLayout;

        public DocumentGenerationService(
            IDocumentStorage documentStorage,
            EventDocumentFactory documentFactory,
            [FromKeyedServices("professional")] IPosterLayoutStrategy professionalLayout,
            [FromKeyedServices("minimal")] IPosterLayoutStrategy minimalLayout,
            [FromKeyedServices("conference")] IPosterLayoutStrategy conferenceLayout)
        {
            _documentStorage = documentStorage;
            _documentFactory = documentFactory;
            _professionalLayout = professionalLayout;
            _minimalLayout = minimalLayout;
            _conferenceLayout = conferenceLayout;
        }

        public string SaveDocument(byte[] pdfBytes, string fileName)
        {
            return _documentStorage.SaveDocument(pdfBytes, fileName);
        }

        public byte[] GenerateDocument(Event eventItem, string documentType, string? layout = null)
        {
            // Factory Pattern: ask the factory for the correct generator
            IDocumentGenerator generator = _documentFactory.CreateGenerator(documentType);

            // Strategy Pattern: only a poster needs a layout strategy
            IPosterLayoutStrategy? layoutStrategy = null;
            if (documentType.Equals("poster", StringComparison.OrdinalIgnoreCase))
            {
                layoutStrategy = SelectLayoutStrategy(layout);
            }

            return generator.Generate(eventItem, layoutStrategy);
        }

        private IPosterLayoutStrategy SelectLayoutStrategy(string? layout)
        {
            return layout?.Trim().ToLower() switch
            {
                "professional" => _professionalLayout,
                "minimal" => _minimalLayout,
                "conference" => _conferenceLayout,
                _ => throw new ArgumentException($"Unknown poster layout '{layout}'.")
            };
        }
    }
}