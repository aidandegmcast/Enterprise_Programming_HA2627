using Common.Models;
using Presentation.Services.PosterLayouts;

namespace Presentation.Services.DocumentGeneration
{
    public interface IDocumentGenerator
    {
        byte[] Generate(Event eventItem, IPosterLayoutStrategy? layoutStrategy = null);
    }
}
