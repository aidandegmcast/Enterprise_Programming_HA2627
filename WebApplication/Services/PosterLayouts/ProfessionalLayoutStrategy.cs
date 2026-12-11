using Common.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;

namespace Presentation.Services.PosterLayouts
{
    public class ProfessionalLayoutStrategy : IPosterLayoutStrategy
    {
        public byte[] GeneratePoster(Event e)
        {
            return Document.Create(doc => {
                doc.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(60);
                    page.DefaultTextStyle(x => x.FontSize(13));

                    page.Content().AlignMiddle().Column(col =>
                    {
                        col.Spacing(14);
                        col.Item().AlignCenter().Text(e.Title).FontSize(34).Bold();
                        col.Item().PaddingHorizontal(80).LineHorizontal(1.5f);
                        col.Item().AlignCenter().Text(e.Description).Italic();
                        col.Item().PaddingTop(20).AlignCenter().Text($"{e.Date:dddd, dd MMMM yyyy · HH:mm}").SemiBold();
                        col.Item().AlignCenter().Text($"Venue: {e.Venue}");
                        col.Item().AlignCenter().Text($"Category: {e.Category}");
                        col.Item().AlignCenter().Text($"Organised by {e.Organiser}");
                        col.Item().PaddingTop(20).AlignCenter().Text($"Tickets: €{e.TicketPrice:0.00}").FontSize(18).Bold();
                    });
                });
            }).GeneratePdf();
        }
    }
}
