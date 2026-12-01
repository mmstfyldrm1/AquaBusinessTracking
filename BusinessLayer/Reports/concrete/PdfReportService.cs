using BusinessLayer.Reports.@abstract;
using DTOLayer.Dtos.Report.PapperMachineDtos;
using DTOLayer.Dtos.Report.PapperMachineDtos.MachineDtos;
using DTOLayer.Dtos.SalesScale;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using System.Globalization;

namespace BusinessLayer.Reports.concrete
{
    public class PdfReportService : IPdfReportService
    {
        public byte[] GenerateTestPdf()
        {
            var pdf = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);

                    page.Header()
                        .Text("Aqua MES - Test Raporu")
                        .FontSize(20)
                        .Bold();

                    page.Content()
                        .PaddingVertical(20)
                        .Column(column =>
                        {
                            column.Item().Text("PDF oluşturma testi başarılı.");
                            column.Item().Text(
                                $"Oluşturulma Tarihi: {DateTime.Now:dd.MM.yyyy HH:mm}");
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text("Aqua MES")
                        .FontSize(9);
                });
            }).GeneratePdf();

            return pdf;
        }


        public byte[] GenerateMachineDailyReportPdf(MachineDailyReportDto report)
        {
            var culture = new CultureInfo("tr-TR");

            return Document.Create(document =>
            {
                document.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(35);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Column(column =>
                    {
                        column.Item()
                            .Text("GÜNLÜK MAKİNE ÜRETİM RAPORU")
                            .FontSize(18)
                            .Bold()
                            .FontColor(Colors.Blue.Darken2);

                        column.Item()
                            .PaddingTop(5)
                            .Text(report.MachineName)
                            .FontSize(13)
                            .SemiBold();

                        column.Item()
                            .Text($"Rapor Tarihi: {report.ReportDate:dd.MM.yyyy}");

                        column.Item()
                            .PaddingTop(10)
                            .LineHorizontal(1)
                            .LineColor(Colors.Grey.Lighten1);
                    });

                    page.Content().PaddingVertical(20).Column(column =>
                    {
                        column.Item()
                            .Text("Makine Verileri")
                            .FontSize(13)
                            .Bold();

                        column.Item().PaddingTop(10).Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(3);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(1);
                            });

                            table.Header(header =>
                            {
                                header.Cell()
                                    .Background(Colors.Blue.Darken2)
                                    .Padding(6)
                                    .Text("Parametre")
                                    .FontColor(Colors.White)
                                    .SemiBold();

                                header.Cell()
                                    .Background(Colors.Blue.Darken2)
                                    .Padding(6)
                                    .Text("Değer")
                                    .FontColor(Colors.White)
                                    .SemiBold();

                                header.Cell()
                                    .Background(Colors.Blue.Darken2)
                                    .Padding(6)
                                    .Text("Birim")
                                    .FontColor(Colors.White)
                                    .SemiBold();
                            });

                            foreach (var item in report.Items)
                            {
                                var valueText = item.Value.HasValue
                                    ? item.Value.Value.ToString("N2", culture)
                                    : "Eksik Veri";

                                table.Cell()
                                    .BorderBottom(1)
                                    .BorderColor(Colors.Grey.Lighten2)
                                    .Padding(6)
                                    .Text(item.DisplayName);

                                table.Cell()
                                    .BorderBottom(1)
                                    .BorderColor(Colors.Grey.Lighten2)
                                    .Padding(6)
                                    .Text(valueText);

                                table.Cell()
                                    .BorderBottom(1)
                                    .BorderColor(Colors.Grey.Lighten2)
                                    .Padding(6)
                                    .Text(item.Unit);
                            }
                        });

                        if (report.HasMissingData)
                        {
                            column.Item()
                                .PaddingTop(15)
                                .Background(Colors.Orange.Lighten4)
                                .Padding(10)
                                .Text("Uyarı: Bazı parametreler için kapanış verisi bulunamadı.")
                                .FontColor(Colors.Orange.Darken3);
                        }

                        column.Item()
                            .PaddingTop(20)
                            .Text($"Rapor oluşturulma zamanı: {DateTime.Now:dd.MM.yyyy HH:mm}")
                            .FontSize(8)
                            .FontColor(Colors.Grey.Darken1);
                    });

                    page.Footer()
                        .AlignCenter()
                        .Text("AquaBusinessTracking - Günlük Makine Raporu")
                        .FontSize(8)
                        .FontColor(Colors.Grey.Darken1);
                });
            }).GeneratePdf();
        }

        public byte[] GenerateSalesScaleReportPdf(SalesScaleDailyReportDto report)
        {
            var culture = new CultureInfo("tr-TR");
            string N(decimal v) => v.ToString("N2", culture);

            return Document.Create(document =>
            {
                document.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(9));

                    page.Header().Column(column =>
                    {
                        column.Item().Text("GÜNLÜK SATIŞ KANTAR RAPORU")
                            .FontSize(18).Bold().FontColor(Colors.Blue.Darken2);

                        column.Item().Text($"Rapor Tarihi: {report.ReportDate:dd.MM.yyyy}");

                        column.Item().PaddingTop(8)
                            .LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                    });

                    page.Content().PaddingVertical(15).Column(column =>
                    {
                        column.Spacing(15);

                        // Ortalama fark (sıfıra bölme korumalı)
                        var avgGap = report.TotalCount > 0 ? report.TotalGap / report.TotalCount : 0m;

                        // Özet kutusu
                        column.Item().Background(Colors.Grey.Lighten4).Padding(10).Row(row =>
                        {
                            row.RelativeItem().Text($"Toplam Kayıt: {report.TotalCount}").SemiBold();
                            row.RelativeItem().Text($"İrsaliye: {N(report.TotalDelivery)}").SemiBold();
                            row.RelativeItem().Text($"Kantar: {N(report.TotalScale)}").SemiBold();
                            row.RelativeItem().Text($"Toplam Fark: {N(report.TotalGap)}").SemiBold();
                            row.RelativeItem().Text($"Ortalama Fark: {N(avgGap)}").SemiBold();
                        });

                        // Kayıt listesi
                        column.Item().Text("Kantar Kayıtları").FontSize(12).Bold();

                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(c =>
                            {
                                c.ConstantColumn(45);   // Saat
                                c.ConstantColumn(70);   // Plaka
                                c.RelativeColumn(3);    // Müşteri
                                c.RelativeColumn(1.5f); // İrsaliye No
                                c.RelativeColumn(1);    // Kantar No
                                c.RelativeColumn(1.5f); // İrsaliye Miktarı
                                c.RelativeColumn(1.5f); // Kantar Miktarı
                                c.RelativeColumn(1.2f); // Fark
                            });

                            void HeaderCell(string title, bool right = false)
                            {
                                var c = table.Cell().Background(Colors.Blue.Darken2).Padding(4).AlignMiddle();
                                if (right) c.AlignRight().Text(title).FontColor(Colors.White).SemiBold();
                                else c.Text(title).FontColor(Colors.White).SemiBold();
                            }

                            void Cell(string text, bool right = false)
                            {
                                var c = table.Cell().BorderBottom(1)
                                    .BorderColor(Colors.Grey.Lighten2).Padding(4).AlignMiddle();
                                if (right) c.AlignRight().Text(text);
                                else c.Text(text);
                            }

                            table.Header(h =>
                            {
                                HeaderCell("Saat");
                                HeaderCell("Plaka");
                                HeaderCell("Müşteri");
                                HeaderCell("İrsaliye No");
                                HeaderCell("Kantar No", true);
                                HeaderCell("İrsaliye Mik.", true);
                                HeaderCell("Kantar Mik.", true);
                                HeaderCell("Fark", true);
                            });

                            foreach (var x in report.Items)
                            {
                                Cell(x.ScaleHours.ToString("HH:mm"));
                                Cell(x.TruckPlate ?? "-");
                                Cell(x.CurrentAccountName ?? "-");
                                Cell(x.DeliveryNumber ?? "-");
                                Cell(x.ScaleNo.ToString("0", culture), true);
                                Cell(N(x.DeliveryQuantity), true);
                                Cell(N(x.ScaleQuantity), true);
                                Cell(N(x.ScaleQuantity - x.DeliveryQuantity), true);
                            }
                        });

                        // Müşteri özeti
                        column.Item().Text("Müşteri Bazlı Özet").FontSize(12).Bold();

                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(c =>
                            {
                                c.RelativeColumn(4);    // Müşteri
                                c.RelativeColumn(1);    // Adet
                                c.RelativeColumn(2);    // İrsaliye Mik.
                                c.RelativeColumn(2);    // Kantar Mik.
                                c.RelativeColumn(1.5f); // Toplam Fark
                                c.RelativeColumn(1.5f); // Ortalama Fark
                            });

                            void HeaderCell(string title, bool right = false)
                            {
                                var c = table.Cell().Background(Colors.Blue.Darken2).Padding(4).AlignMiddle();
                                if (right) c.AlignRight().Text(title).FontColor(Colors.White).SemiBold();
                                else c.Text(title).FontColor(Colors.White).SemiBold();
                            }

                            void Cell(string text, bool right = false)
                            {
                                var c = table.Cell().BorderBottom(1)
                                    .BorderColor(Colors.Grey.Lighten2).Padding(4).AlignMiddle();
                                if (right) c.AlignRight().Text(text);
                                else c.Text(text);
                            }

                            table.Header(h =>
                            {
                                HeaderCell("Müşteri");
                                HeaderCell("Adet", true);
                                HeaderCell("İrsaliye Mik.", true);
                                HeaderCell("Kantar Mik.", true);
                                HeaderCell("Toplam Fark", true);
                                HeaderCell("Ort. Fark", true);
                            });

                            foreach (var s in report.CustomerSummary)
                            {
                                var avg = s.Count > 0 ? s.Gap / s.Count : 0m;

                                Cell(s.CustomerName ?? "-");
                                Cell(s.Count.ToString(), true);
                                Cell(N(s.DeliveryQuantity), true);
                                Cell(N(s.ScaleQuantity), true);
                                Cell(N(s.Gap), true);
                                Cell(N(avg), true);
                            }
                        });

                        column.Item().Text($"Rapor oluşturulma zamanı: {DateTime.Now:dd.MM.yyyy HH:mm}")
                            .FontSize(8).FontColor(Colors.Grey.Darken1);
                    });

                    page.Footer().AlignCenter()
                        .Text(t =>
                        {
                            t.Span("AquaBusinessTracking - Günlük Satış Kantar Raporu - Sayfa ").FontSize(8);
                            t.CurrentPageNumber().FontSize(8);
                        });
                });
            }).GeneratePdf();
        }

        public byte[] GenerateMachinePeriodReportPdf(MachinePeriodReportDto report)
        {
            var culture = new CultureInfo("tr-TR");

            var machineTags = report.Tags.Where(t => !t.IsChemical).ToList();
            var chemicalTags = report.Tags.Where(t => t.IsChemical).ToList();

            string Fmt(double? v) => v.HasValue ? v.Value.ToString("N2", culture) : "–";

            static QuestPDF.Infrastructure.IContainer HeaderCell(QuestPDF.Infrastructure.IContainer c) =>
                c.Background(Colors.Blue.Darken2).PaddingVertical(5).PaddingHorizontal(5);

            static QuestPDF.Infrastructure.IContainer BodyCell(QuestPDF.Infrastructure.IContainer c) =>
                c.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingVertical(4).PaddingHorizontal(5);

            void ComposeHeader(QuestPDF.Infrastructure.IContainer container)
            {
                container.Column(column =>
                {
                    column.Item()
                        .Text($"{report.Days.Count} GÜNLÜK MAKİNE ÜRETİM RAPORU")
                        .FontSize(18)
                        .Bold()
                        .FontColor(Colors.Blue.Darken2);

                    column.Item()
                        .PaddingTop(5)
                        .Text(report.MachineName)
                        .FontSize(13)
                        .SemiBold();

                    column.Item()
                        .Text($"Rapor Dönemi: {report.StartDate:dd.MM.yyyy} – {report.EndDate:dd.MM.yyyy}");

                    column.Item()
                        .PaddingTop(10)
                        .LineHorizontal(1)
                        .LineColor(Colors.Grey.Lighten1);
                });
            }

            void ComposeFooter(QuestPDF.Infrastructure.IContainer container)
            {
                container.AlignCenter().Text(t =>
                {
                    t.DefaultTextStyle(s => s.FontSize(8).FontColor(Colors.Grey.Darken1));
                    t.Span("AquaBusinessTracking - Dönemsel Makine Raporu  |  Sayfa ");
                    t.CurrentPageNumber();
                    t.Span(" / ");
                    t.TotalPages();
                });
            }

            // Parametre özet tablosu (Toplam / Ortalama / Min / Max / Eksik Gün)
            void SummaryTable(ColumnDescriptor column, string title, List<MachinePeriodTagDto> items)
            {
                if (!items.Any()) return;

                column.Item()
                    .PaddingTop(15)
                    .Text(title)
                    .FontSize(13)
                    .Bold();

                column.Item().PaddingTop(8).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(3);   // Parametre
                        columns.RelativeColumn(1);   // Birim
                        columns.RelativeColumn(1.5f);// Toplam
                        columns.RelativeColumn(1.5f);// Ortalama
                        columns.RelativeColumn(1.5f);// Min
                        columns.RelativeColumn(1.5f);// Max
                        columns.RelativeColumn(1);   // Eksik
                    });

                    table.Header(header =>
                    {
                        foreach (var h in new[] { "Parametre", "Birim", "Toplam", "Ortalama", "Min", "Max", "Eksik Gün" })
                        {
                            header.Cell().Element(HeaderCell)
                                .Text(h).FontColor(Colors.White).SemiBold().FontSize(9);
                        }
                    });

                    foreach (var item in items)
                    {
                        table.Cell().Element(BodyCell).Text(item.DisplayName);
                        table.Cell().Element(BodyCell).Text(item.Unit ?? "");
                        table.Cell().Element(BodyCell).AlignRight().Text(Fmt(item.Total));
                        table.Cell().Element(BodyCell).AlignRight().Text(Fmt(item.Average));
                        table.Cell().Element(BodyCell).AlignRight().Text(Fmt(item.Min));
                        table.Cell().Element(BodyCell).AlignRight().Text(Fmt(item.Max));

                        var missing = table.Cell().Element(BodyCell).AlignCenter()
                            .Text(item.MissingDays.ToString());
                        if (item.MissingDays > 0)
                            missing.FontColor(Colors.Orange.Darken3).SemiBold();
                    }
                });
            }

            return Document.Create(document =>
            {
                // ---------- SAYFA 1: ÖZET ----------
                document.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(35);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Element(ComposeHeader);

                    page.Content().PaddingVertical(10).Column(column =>
                    {
                        SummaryTable(column, "Makine Verileri Özeti", machineTags);
                        SummaryTable(column, "Kimyasal Tüketim Özeti", chemicalTags);

                        if (report.HasMissingData)
                        {
                            column.Item()
                                .PaddingTop(15)
                                .Background(Colors.Orange.Lighten4)
                                .Padding(10)
                                .Text("Uyarı: Bazı günler için kapanış verisi bulunamadı. Eksik günler hesaplamalara dahil edilmemiştir.")
                                .FontColor(Colors.Orange.Darken3);
                        }

                        column.Item()
                            .PaddingTop(20)
                            .Text($"Rapor oluşturulma zamanı: {DateTime.Now:dd.MM.yyyy HH:mm}")
                            .FontSize(8)
                            .FontColor(Colors.Grey.Darken1);
                    });

                    page.Footer().Element(ComposeFooter);
                });

                // ---------- SAYFA 2: GÜNLÜK DETAY (yatay) ----------
                if (machineTags.Any())
                {
                    document.Page(page =>
                    {
                        page.Size(PageSizes.A4.Landscape());
                        page.Margin(25);
                        page.DefaultTextStyle(x => x.FontSize(7.5f));

                        page.Header().Element(ComposeHeader);

                        page.Content().PaddingVertical(10).Column(column =>
                        {
                            column.Item()
                                .Text("Makine Verileri – Günlük Kapanış Değerleri")
                                .FontSize(12)
                                .Bold();

                            column.Item().PaddingTop(8).Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.ConstantColumn(58); // Tarih
                                    foreach (var _ in machineTags)
                                        columns.RelativeColumn();
                                });

                                table.Header(header =>
                                {
                                    header.Cell().Element(HeaderCell)
                                        .Text("Tarih").FontColor(Colors.White).SemiBold();

                                    foreach (var t in machineTags)
                                    {
                                        header.Cell().Element(HeaderCell).AlignCenter()
                                            .Text(string.IsNullOrWhiteSpace(t.Unit)
                                                ? t.DisplayName
                                                : $"{t.DisplayName} ({t.Unit})")
                                            .FontColor(Colors.White).SemiBold().FontSize(7);
                                    }
                                });

                                for (int i = 0; i < report.Days.Count; i++)
                                {
                                    var day = report.Days[i];
                                    var bg = i % 2 == 1 ? Colors.Grey.Lighten5 : Colors.White;

                                    table.Cell().Element(BodyCell).Background(bg)
                                        .Text(day.ToString("dd.MM.yyyy ddd", culture));

                                    foreach (var t in machineTags)
                                    {
                                        var v = t.DailyValues.GetValueOrDefault(day);
                                        var cell = table.Cell().Element(BodyCell).Background(bg)
                                            .AlignRight().Text(Fmt(v));

                                        if (!v.HasValue)
                                            cell.FontColor(Colors.Orange.Darken3);
                                    }
                                }

                                // Alt satırlar: Toplam & Ortalama
                                void FooterRow(string label, Func<MachinePeriodTagDto, double?> selector)
                                {
                                    table.Cell().Background(Colors.Blue.Lighten5).Padding(5)
                                        .Text(label).Bold();

                                    foreach (var t in machineTags)
                                    {
                                        table.Cell().Background(Colors.Blue.Lighten5).Padding(5)
                                            .AlignRight().Text(Fmt(selector(t))).Bold();
                                    }
                                }

                                FooterRow("Toplam", t => t.Total);
                                FooterRow("Ortalama", t => t.Average);
                            });
                        });

                        page.Footer().Element(ComposeFooter);
                    });
                }
            }).GeneratePdf();
        }
    }
}