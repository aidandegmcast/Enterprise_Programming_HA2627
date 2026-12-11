using Common.Models;
using Presentation.Services.DocumentStorage;
using System.Security;

namespace Presentation.Services.DocumentGeneration
{
    public class DocumentGenerationService
    {
        private readonly IDocumentStorage _documentStorage;

        public DocumentGenerationService(IDocumentStorage documentStorage)
        {
            _documentStorage = documentStorage;
        }

        public string SaveDocument(byte[] pdfBytes, string fileName)
        {
            return _documentStorage.SaveDocument(pdfBytes, fileName);
        }

        public byte[] GenerateDocument(Event eventItem, string documentType, string? layout = null)
        {
            throw new NotImplementedException();
        }

    }
}
