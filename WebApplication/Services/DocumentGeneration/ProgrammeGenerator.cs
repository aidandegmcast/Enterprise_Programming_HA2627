using Common.Models;
using Presentation.Services.DocumentGeneration;
using Presentation.Services.PosterLayouts;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Presentation.Services.DocumentGeneration
{
    public class ProgrammeGenerator : IDocumentGenerator
    {
        public byte[] Generate(Event e, IPosterLayoutStrategy? layoutStrategy = null)
        {
            var sessions = e.Sessions?.OrderBy(s => s.StartTime).ToList() ?? new List<Session>();

            return Document.Create(doc =>
            {
                doc.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);
                    page.DefaultTextStyle(x => x.FontSize(11));

                    page.Header().Column(h =>
                    {
                        h.Item().Text($"{e.Title} — Programme").FontSize(22).Bold();
                        h.Item().Text($"{e.Date:dddd, dd MMMM yyyy} · {e.Venue} · Organised by {e.Organiser}");
                        h.Item().Text($"{e.Category} · Tickets €{e.TicketPrice:0.00}");
                        h.Item().PaddingVertical(8).LineHorizontal(1);
                    });

                    page.Content().Column(col =>
                    {
                        col.Spacing(10);
                        col.Item().Text(e.Description);

                        if (!sessions.Any())
                        {
                            col.Item().Text("No sessions scheduled yet.").Italic();
                            return;
                        }

                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(c =>
                            {
                                c.ConstantColumn(90);  // Time
                                c.RelativeColumn(3);   // Title
                                c.RelativeColumn(2);   // Speaker
                                c.RelativeColumn(1);   // Room
                            });

                            table.Header(hdr =>
                            {
                                hdr.Cell().Element(HeaderCell).Text("Time").Bold();
                                hdr.Cell().Element(HeaderCell).Text("Session").Bold();
                                hdr.Cell().Element(HeaderCell).Text("Speaker").Bold();
                                hdr.Cell().Element(HeaderCell).Text("Room").Bold();
                            });

                            foreach (var s in sessions)
                            {
                                table.Cell().Element(Cell).Text($"{s.StartTime:HH:mm}–{s.EndTime:HH:mm}");
                                table.Cell().Element(Cell).Text(s.Title);
                                table.Cell().Element(Cell).Text(s.Speaker);
                                table.Cell().Element(Cell).Text(s.Room);
                            }
                        });
                    });

                    page.Footer().AlignCenter().Text(t => { t.Span("Page "); t.CurrentPageNumber(); });
                });
            }).GeneratePdf();
        }

        private static IContainer HeaderCell(IContainer c) => c.Background(Colors.Grey.Lighten2).Padding(5);
        private static IContainer Cell(IContainer c) => c.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5);
    }
}