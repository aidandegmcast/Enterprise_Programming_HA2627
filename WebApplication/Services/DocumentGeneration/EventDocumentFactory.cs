namespace Presentation.Services.DocumentGeneration
{
    public class EventDocumentFactory
    {
        public IDocumentGenerator CreateGenerator(string documentType)
        {
            return documentType?.Trim().ToLower() switch
            {
                "poster" => new PosterGenerator(),
                "programme" => new ProgrammeGenerator(),
                _ => throw new ArgumentException($"Unknown document type: '{documentType}'.")
            };
        }
    }
}
