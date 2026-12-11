namespace Presentation.Services.DocumentStorage
{
    public class HostedDocumentStorage : IDocumentStorage
    {
        private const string FolderName = "documents";
        private readonly IWebHostEnvironment _environment;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public HostedDocumentStorage(IWebHostEnvironment environment,
                                     IHttpContextAccessor httpContextAccessor)
        {
            _environment = environment;
            _httpContextAccessor = httpContextAccessor;
        }

        public string SaveDocument(byte[] pdfBytes, string fileName)
        {
            // wwwroot/documents
            string folderPath = Path.Combine(_environment.WebRootPath, FolderName);
            Directory.CreateDirectory(folderPath); // no-op if it already exists

            string safeFileName = MakeSafeUniqueFileName(fileName);
            System.IO.File.WriteAllBytes(Path.Combine(folderPath, safeFileName), pdfBytes);

            var request = _httpContextAccessor.HttpContext?.Request
                ?? throw new InvalidOperationException("No active HTTP request.");

            // e.g. https://yoursite.com/documents/Tech-Summit-poster-20261211084500.pdf
            return $"{request.Scheme}://{request.Host}{request.PathBase}/{FolderName}/{safeFileName}";
        }

        private static string MakeSafeUniqueFileName(string fileName)
        {
            // GetFileNameWithoutExtension also strips any "../" path tricks
            string name = Path.GetFileNameWithoutExtension(fileName);
            foreach (char c in Path.GetInvalidFileNameChars())
                name = name.Replace(c, '-');
            name = name.Replace(' ', '-');

            // Timestamp so a second poster for the same event doesn't overwrite the first
            return $"{name}-{DateTime.Now:yyyyMMddHHmmss}.pdf";
        }
    }
}