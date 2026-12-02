using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using Hotel.DomainModel.Entities;

namespace Hotel.PL.Services;

public class PdfReportService
{
    public void GenerateBookingsReport(IEnumerable<Booking> bookings, string filePath, DateTime from, DateTime to)
    {
        Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(30);
                page.DefaultTextStyle(x => x.FontSize(10));

                // Шапка
                page.Header().Column(col =>
                {
                    col.Item().Text("Гостиничный комплекс «БАРС»").FontSize(20).Bold().FontColor(Colors.Blue.Darken2);
                    col.Item().Text($"Отчёт по бронированиям за период: {from:dd.MM.yyyy} - {to:dd.MM.yyyy}").FontSize(12);
                    col.Item().PaddingTop(10).LineHorizontal(1).LineColor(Colors.Grey.Medium);
                });

                // Контент (таблица)
                page.Content().PaddingVertical(15).Table(table =>
                {
                    // Заголовки таблицы
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(30);
                        columns.RelativeColumn(3);
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(2);
                    });

                    table.Header(header =>
                    {
                        header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("№").Bold();
                        header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Гость").Bold();
                        header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Номер").Bold();
                        header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Заезд").Bold();
                        header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Выезд").Bold();
                        header.Cell().Background(Colors.Grey.Lighten2).Padding(5).Text("Сумма").Bold();
                    });

                    // Данные
                    int index = 1;
                    foreach (var booking in bookings)
                    {
                        table.Cell().Padding(5).Text(index.ToString());
                        table.Cell().Padding(5).Text(booking.Guest?.FullName ?? "—");
                        table.Cell().Padding(5).Text(booking.Room?.RoomNumber ?? "—");
                        table.Cell().Padding(5).Text(booking.CheckInDate.ToString("dd.MM.yyyy"));
                        table.Cell().Padding(5).Text(booking.CheckOutDate.ToString("dd.MM.yyyy"));
                        table.Cell().Padding(5).Text($"{booking.TotalPrice:F2} руб.");
                        index++;
                    }

                    // Итоговая строка
                    table.Cell().ColumnSpan(5).Padding(5).AlignRight().Text("Итого:").Bold();
                    table.Cell().Padding(5).Text($"{bookings.Sum(b => b.TotalPrice):F2} руб.").Bold();
                });

                // Подвал
                page.Footer().AlignCenter().Text(x =>
                {
                    x.Span("Страница ");
                    x.CurrentPageNumber();
                    x.Span(" из ");
                    x.TotalPages();
                });
            });
        }).GeneratePdf(filePath);
    }
}