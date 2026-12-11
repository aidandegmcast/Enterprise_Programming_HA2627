using Common.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;

namespace Presentation.Services.PosterLayouts
{
    public class MinimalLayoutStrategy : IPosterLayoutStrategy
    {
        public byte[] GeneratePoster(Event e)
        {
            return Document.Create(doc =>
            {
                doc.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(50);
                    page.DefaultTextStyle(x => x.FontSize(11).FontColor(Colors.Grey.Darken3));

                    page.Content().Column(col =>
                    {
                        col.Spacing(6);
                        col.Item().Text(e.Title).FontSize(26).FontColor(Colors.Black);
                        col.Item().PaddingBottom(20).Text(e.Description);
                        col.Item().Text($"Date       {e.Date:dd/MM/yyyy HH:mm}");
                        col.Item().Text($"Venue      {e.Venue}");
                        col.Item().Text($"Category   {e.Category}");
                        col.Item().Text($"Organiser  {e.Organiser}");
                        col.Item().Text($"Price      €{e.TicketPrice:0.00}");
                    });
                });
            }).GeneratePdf();
        }
    }
}
