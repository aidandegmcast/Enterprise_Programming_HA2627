namespace Presentation.Services.DocumentStorage
{
    public interface IDocumentStorage
    {
        string SaveDocument(byte[] pdfBytes, string fileName);
    }
}
