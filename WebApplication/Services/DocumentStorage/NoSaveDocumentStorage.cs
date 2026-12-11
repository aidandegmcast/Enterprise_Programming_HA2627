using System.Diagnostics.CodeAnalysis;
using System.Reflection.Metadata.Ecma335;

namespace Presentation.Services.DocumentStorage
{
    public class NoSaveDocumentStorage : IDocumentStorage
    {
        public string SaveDocument(byte[] pdfBytes, string fileName)
        {
            return Convert.ToBase64String(pdfBytes);
        }
    }
}
