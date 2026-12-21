// <copyright file="PortalServiceReportPdfRenderer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.Portal;

namespace FatturaFacile.Application.Portal.Common;

/// <summary>
/// Renders a customer portal service report PDF.
/// </summary>
public static class PortalServiceReportPdfRenderer
{
    /// <summary>Renders the service report PDF.</summary>
    /// <param name="report">The service report.</param>
    /// <param name="lines">The service report lines.</param>
    /// <returns>The rendered PDF file DTO.</returns>
    public static PortalPdfFileDto Render(PortalServiceReport report, IReadOnlyList<PortalServiceReportLine> lines)
    {
        ArgumentNullException.ThrowIfNull(report);
        ArgumentNullException.ThrowIfNull(lines);

        var reportDateText = report.ReportDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? "-";
        var totalHoursText = report.TotalHours.ToString("0.00", CultureInfo.InvariantCulture);
        var signedText = report.SignedAt is { } signedAt ? signedAt.ToString("O", CultureInfo.InvariantCulture) : "No";

        List<string> textLines =
        [
            $"Report Number: {report.ReportNumber}",
            $"Status: {report.Status}",
            $"Date: {reportDateText}",
            $"Site Address: {report.SiteAddress ?? "-"}",
            $"Total Hours: {totalHoursText}",
            $"Signed: {signedText}",
        ];

        if (!string.IsNullOrWhiteSpace(report.CustomerNotes))
        {
            textLines.Add($"Notes: {report.CustomerNotes}");
        }

        if (lines.Count > 0)
        {
            textLines.Add(string.Empty);
            textLines.Add("Lines:");
            foreach (var line in lines.OrderBy(l => l.Position))
            {
                var unit = string.IsNullOrWhiteSpace(line.UnitOfMeasure) ? string.Empty : $" {line.UnitOfMeasure}";
                textLines.Add(string.Create(
                    CultureInfo.InvariantCulture,
                    $"- {line.Description} | Qty: {line.Quantity:0.##}{unit} | Unit: {line.UnitPrice:0.00} | Total: {line.LineTotal:0.00}"));
            }
        }

        var bytes = SimplePdfWriter.Write($"Service Report {report.ReportNumber}", textLines);
        var fileName = PortalPrintTemplateSupport.SanitizeFileName($"service-report-{report.ReportNumber}.pdf");
        return new PortalPdfFileDto(bytes, "application/pdf", fileName);
    }
}
