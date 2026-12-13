// <copyright file="GetManifestDocumentQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Manifests;

/// <summary>
/// Handles <see cref="GetManifestDocumentQuery"/>.
/// </summary>
/// <param name="manifests">The manifests.</param>
/// <param name="packages">The shipment load units.</param>
/// <param name="units">The load units.</param>
/// <param name="reader">The reader.</param>
/// <param name="translator">The translator.</param>
public sealed class GetManifestDocumentQueryHandler(
    IRepository<WmsCarrierManifest> manifests,
    IRepository<WmsShipmentLoadUnit> packages,
    IRepository<LoadUnit> units,
    ManifestReader reader,
    ITranslator translator)
    : IRequestHandler<GetManifestDocumentQuery, ManifestDocumentFile>
{
    private static readonly (string Key, string Fallback)[] Columns =
    [
        ("shipment", "Shipment"), ("tracking", "Tracking"), ("recipient", "Recipient"), ("country", "Country"),
        ("parcels", "Parcels"), ("weight", "Weight kg"), ("sscc", "SSCC"),
    ];

    /// <inheritdoc />
    public Task<ManifestDocumentFile> Handle(GetManifestDocumentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Cell(string tag, string value) => $"<{tag}>{WebUtility.HtmlEncode(value)}</{tag}>";

    private static string Html(string heading, string subtitle, string footer, IEnumerable<string> head, IEnumerable<string[]> rows)
    {
        var html = new StringBuilder("<html><head><meta charset=\"utf-8\"><style>body{font-family:Helvetica,Arial,sans-serif;font-size:11px}table{width:100%;border-collapse:collapse;margin-bottom:12px}th,td{border:1px solid #444;padding:4px;text-align:left}th{background:#eee}h1{font-size:18px}</style></head><body>");
        _ = html.Append(Cell("h1", heading)).Append(Cell("div", subtitle)).Append("<br><table><thead><tr>")
            .AppendJoin(string.Empty, head.Select(h => Cell("th", h))).Append("</tr></thead><tbody>");
        foreach (var row in rows)
        {
            _ = html.Append("<tr>").AppendJoin(string.Empty, row.Select(c => Cell("td", c))).Append("</tr>");
        }

        return html.Append("</tbody></table>").Append(Cell("div", footer)).Append("</body></html>").ToString();
    }

    private async Task<ManifestDocumentFile> HandleCoreAsync(GetManifestDocumentQuery request, CancellationToken cancellationToken)
    {
        var manifest = await manifests.GetByIdAsync(request.ManifestId, cancellationToken).ConfigureAwait(false) ?? throw ManifestErrors.NotFound();
        var carrier = (await reader.PresentAsync([manifest], cancellationToken).ConfigureAwait(false))[0].Carrier;
        var shipments = await reader.ShipmentsOfAsync(manifest.Id, cancellationToken).ConfigureAwait(false);
        var rows = new List<string[]>(shipments.Count);
        foreach (var shipment in shipments)
        {
            var shipmentId = shipment.Id;
            var unitIds = (await packages.ListAsync(p => p.ShipmentId == shipmentId, cancellationToken).ConfigureAwait(false)).Select(p => p.LoadUnitId).ToList();
            var codes = (await units.ListAsync(u => unitIds.Contains(u.Id), cancellationToken).ConfigureAwait(false)).Select(u => u.Sscc).OfType<string>();
            rows.Add(
            [
                shipment.ShipmentNumber,
                shipment.TrackingNumber ?? string.Empty,
                shipment.RecipientName,
                shipment.DestinationCountry,
                (shipment.ParcelsCount + shipment.PalletsCount).ToString(CultureInfo.InvariantCulture),
                shipment.GrossWeightKg.ToString("0.000", CultureInfo.InvariantCulture),
                string.Join(", ", codes),
            ]);
        }

        var title = await translator.TranslateAsync("wms.dispatch.manifest_title", cancellationToken: cancellationToken).ConfigureAwait(false) ?? "Carrier manifest";
        var totals = await translator.TranslateAsync("wms.dispatch.totals", cancellationToken: cancellationToken).ConfigureAwait(false) ?? "Totals";
        var head = new List<string>(Columns.Length);
        foreach (var (key, fallback) in Columns)
        {
            head.Add(await translator.TranslateAsync("wms.dispatch." + key, cancellationToken: cancellationToken).ConfigureAwait(false) ?? fallback);
        }

        var heading = $"{title} {manifest.ManifestNumber}";
        var subtitle = string.Create(CultureInfo.InvariantCulture, $"{carrier?.Name} - {manifest.ManifestDate:yyyy-MM-dd}");
        var footer = string.Create(CultureInfo.InvariantCulture, $"{totals}: {manifest.ShipmentsCount} / {manifest.ParcelsCount} / {manifest.TotalWeightKg:0.000} kg");
        var fileName = manifest.ManifestNumber + ".pdf";
        if (string.Equals(request.Format, "html", StringComparison.OrdinalIgnoreCase))
        {
            return new ManifestDocumentFile(Html(heading, subtitle, footer, head, rows), ReadOnlyMemory<byte>.Empty, fileName);
        }

        var lines = new List<string> { subtitle, string.Empty, string.Join(" | ", head) };
        lines.AddRange(rows.Select(r => string.Join(" | ", r)));
        lines.Add(string.Empty);
        lines.Add(footer);
        return new ManifestDocumentFile(Html: null, SimplePdfWriter.Write(heading, lines), fileName);
    }
}
