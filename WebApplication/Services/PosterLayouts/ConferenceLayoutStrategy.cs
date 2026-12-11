using Common.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;

namespace Presentation.Services.PosterLayouts
{
    public class ConferenceLayoutStrategy : IPosterLayoutStrategy
    {
        public byte[] GeneratePoster(Event e)
        {
            return Document.Create(doc =>
            {
                doc.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(0);
                    page.DefaultTextStyle(x => x.FontSize(14));

                    page.Content().Column(col =>
                    {
                        col.Item().Background(Colors.Blue.Darken3).Padding(40).Column(h =>
                        {
                            h.Item().Text(e.Category.ToUpper()).FontColor(Colors.Amber.Lighten2).Bold();
                            h.Item().Text(e.Title).FontSize(42).ExtraBold().FontColor(Colors.White);
                        });

                        col.Item().Padding(40).Column(body =>
                        {
                            body.Spacing(10);
                            body.Item().Text(e.Description).FontSize(15);
                            body.Item().PaddingTop(15).Text($"📅 {e.Date:dd MMMM yyyy, HH:mm}").Bold();
                            body.Item().Text($"📍 {e.Venue}");
                            body.Item().Text($"Organiser: {e.Organiser}");
                            body.Item().PaddingTop(20).Background(Colors.Amber.Lighten3).Padding(12)
                                .Text($"Tickets from €{e.TicketPrice:0.00}").FontSize(20).Bold();
                        });
                    });
                });
            }).GeneratePdf();
        }
    }
}
