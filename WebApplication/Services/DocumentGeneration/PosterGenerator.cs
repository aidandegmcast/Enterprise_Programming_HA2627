using Common.Models;
using Presentation.Services.PosterLayouts;

namespace Presentation.Services.DocumentGeneration
{
    public class PosterGenerator : IDocumentGenerator
    {
        public byte[] Generate(Event eventItem, IPosterLayoutStrategy? layoutStrategy = null)
        {
            if (layoutStrategy == null)
                throw new ArgumentNullException(nameof(layoutStrategy), "A poster requires a new layout strategy.");

            return layoutStrategy.GeneratePoster(eventItem);
        }
    }
}
