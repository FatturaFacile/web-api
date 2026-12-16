// <copyright file="GetPackingSessionListQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text;
using FatturaFacile.Application.Ledger.Export;
using MediatR;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>Handles <see cref="GetPackingSessionListQuery"/>.</summary>
/// <param name="guard">The loader of sessions.</param>
/// <param name="builder">The packing list.</param>
/// <param name="texts">The captions.</param>
public sealed class GetPackingSessionListQueryHandler(PackingGuard guard, PackingSessionListBuilder builder, PackingPrintTextReader texts)
    : IRequestHandler<GetPackingSessionListQuery, PackingListDocument>
{
    /// <inheritdoc />
    public Task<PackingListDocument> Handle(GetPackingSessionListQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Row(string tag, IEnumerable<string> cells) =>
        "<tr>" + string.Concat(cells.Select(c => $"<{tag}>{WebUtility.HtmlEncode(c)}</{tag}>")) + "</tr>";

    private static List<string[]> Rows(PackingSessionListDto list) =>
    [
        .. list.Parcels.SelectMany(parcel => parcel.Items.Select((item, index) => new[]
        {
            index == 0 ? string.Create(CultureInfo.InvariantCulture, $"{parcel.ParcelNumber} / {list.ParcelCount}") : string.Empty,
            index == 0 ? parcel.SsccCode ?? string.Empty : string.Empty,
            $"{item.Sku} {item.Description}".Trim(),
            item.LotNumber ?? string.Empty,
            PackingWorkbenchRules.Number(item.Quantity),
            index == 0 ? PackingWorkbenchRules.Number(parcel.WeightKg) : string.Empty,
        })),
    ];

    private async Task<PackingListDocument> HandleCoreAsync(GetPackingSessionListQuery query, CancellationToken cancellationToken)
    {
        var session = await guard.SessionAsync(query.SessionId, cancellationToken).ConfigureAwait(false);
        var list = await builder.BuildAsync(session, cancellationToken).ConfigureAwait(false);
        var fileName = "packing-list-" + list.OrderNumber + ".pdf";
        var format = query.Format ?? "json";
        if (string.Equals(format, "json", StringComparison.Ordinal))
        {
            return new PackingListDocument(list, Html: null, default, fileName);
        }

        var captions = await texts.ReadAsync(cancellationToken).ConfigureAwait(false);
        var title = captions.PackingList + " " + list.OrderNumber;
        var customer = captions.Customer + ": " + list.Customer;
        var totals = captions.DeliveryNote + ": " + (list.DeliveryNoteNumber ?? "-") + " | " + captions.TotalWeight + ": " + PackingWorkbenchRules.Number(list.TotalWeightKg) + " kg";
        string[] headers = [captions.Parcel, "SSCC", captions.Item, captions.Lot, captions.Quantity, captions.Weight];
        var rows = Rows(list);
        if (string.Equals(format, "pdf", StringComparison.Ordinal))
        {
            List<string> text = [customer, .. list.AddressLines, totals, string.Empty, string.Join(" | ", headers), .. rows.Select(r => string.Join(" | ", r))];
            return new PackingListDocument(Data: null, Html: null, SimplePdfWriter.Write(title, text), fileName);
        }

        var html = new StringBuilder("<html><head><meta charset=\"utf-8\"><style>body{font-family:Helvetica,Arial,sans-serif;font-size:11px}table{width:100%;border-collapse:collapse}th,td{border:1px solid #444;padding:4px;text-align:left}</style></head><body>")
            .Append("<h1>").Append(WebUtility.HtmlEncode(title)).Append("</h1>")
            .Append("<p>").Append(WebUtility.HtmlEncode(customer)).Append("<br>").AppendJoin("<br>", list.AddressLines.Select(a => WebUtility.HtmlEncode(a))).Append("</p>")
            .Append("<p>").Append(WebUtility.HtmlEncode(totals)).Append("</p><table>")
            .Append(Row("th", headers));
        foreach (var row in rows)
        {
            _ = html.Append(Row("td", row));
        }

        return new PackingListDocument(Data: null, html.Append("</table></body></html>").ToString(), default, fileName);
    }
}
