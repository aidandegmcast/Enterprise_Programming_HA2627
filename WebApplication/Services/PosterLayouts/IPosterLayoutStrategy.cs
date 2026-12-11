using Common.Models;

namespace Presentation.Services.PosterLayouts
{
    public interface IPosterLayoutStrategy
    {
        byte[] GeneratePoster(Event eventItem);
    }
}
