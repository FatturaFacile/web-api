// <copyright file="GetPickListQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Export;
using MediatR;

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>Handles <see cref="GetPickListQuery"/>.</summary>
/// <param name="guard">The guard.</param>
/// <param name="reader">The reader.</param>
/// <param name="translator">The translator.</param>
public sealed class GetPickListQueryHandler(PickingWaveGuard guard, PickingWaveReader reader, ITranslator translator)
    : IRequestHandler<GetPickListQuery, PickListDocument>
{
    /// <inheritdoc />
    public Task<PickListDocument> Handle(GetPickListQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Number(decimal value) => value.ToString("0.####", CultureInfo.InvariantCulture);

    private static string[] Cells(PickingWaveLineDto line, IReadOnlyDictionary<Guid, PickingWaveOrderDto> orders)
    {
        var destination = line.SalesOrderId is { } single
            ? Destination(orders.GetValueOrDefault(single))
            : string.Join(", ", line.Allocations.Select(a => Destination(orders.GetValueOrDefault(a.SalesOrderId)) + " x " + Number(a.Quantity)));
        return
        [
            line.RouteSequence.ToString(CultureInfo.InvariantCulture),
            line.BinCode ?? string.Empty,
            $"{line.Sku} {line.Name}".Trim(),
            line.LotNumber ?? string.Empty,
            Number(line.QuantityRequested),
            destination,
        ];
    }

    private static string Destination(PickingWaveOrderDto? order) =>
        order is null ? string.Empty : $"{order.OrderNumber} {order.CartSlotCode ?? order.ToteBarcode}";

    private static string Row(string tag, IEnumerable<string> cells) =>
        "<tr>" + string.Concat(cells.Select(c => $"<{tag}>{WebUtility.HtmlEncode(c)}</{tag}>")) + "</tr>";

    private async Task<string> LabelAsync(string key, string fallback, CancellationToken cancellationToken) =>
        await translator.TranslateAsync("wms.print." + key, cancellationToken: cancellationToken).ConfigureAwait(false) ?? fallback;

    private async Task<PickListDocument> HandleCoreAsync(GetPickListQuery request, CancellationToken cancellationToken)
    {
        var wave = await guard.LoadAsync(request.WaveId, cancellationToken).ConfigureAwait(false);
        var detail = await reader.DetailAsync(wave, cancellationToken).ConfigureAwait(false);
        var fileName = detail.WaveNumber + ".pdf";
        var format = request.Format ?? "json";
        if (string.Equals(format, "json", StringComparison.Ordinal))
        {
            return new PickListDocument(detail, Html: null, default, fileName);
        }

        var title = await LabelAsync("pick_list", "Pick list", cancellationToken).ConfigureAwait(false) + " " + detail.WaveNumber;
        var task = await LabelAsync("task", "Task", cancellationToken).ConfigureAwait(false);
        string[] headers =
        [
            "#",
            await LabelAsync("location", "Location", cancellationToken).ConfigureAwait(false),
            await LabelAsync("item", "Item", cancellationToken).ConfigureAwait(false),
            await LabelAsync("lot", "Lot", cancellationToken).ConfigureAwait(false),
            await LabelAsync("quantity", "Quantity", cancellationToken).ConfigureAwait(false),
            await LabelAsync("destination", "Destination", cancellationToken).ConfigureAwait(false),
        ];
        var orders = detail.Orders!.ToDictionary(o => o.SalesOrderId);
        if (string.Equals(format, "pdf", StringComparison.Ordinal))
        {
            var text = new List<string>();
            foreach (var group in detail.Tasks!)
            {
                text.Add($"{task} {group.HandoffSequence.ToString(CultureInfo.InvariantCulture)} - {Number(group.EstimatedWalkDistanceMeters)} m");
                text.Add(string.Join(" | ", headers));
                text.AddRange(group.Lines.Select(l => string.Join(" | ", Cells(l, orders))));
                text.Add(string.Empty);
            }

            return new PickListDocument(Wave: null, Html: null, SimplePdfWriter.Write(title, text), fileName);
        }

        var html = new StringBuilder("<html><head><meta charset=\"utf-8\"><style>body{font-family:Helvetica,Arial,sans-serif;font-size:11px}table{width:100%;border-collapse:collapse}th,td{border:1px solid #444;padding:4px;text-align:left}</style></head><body>")
            .Append("<h1>").Append(WebUtility.HtmlEncode(title)).Append("</h1>");
        foreach (var group in detail.Tasks!)
        {
            _ = html.Append("<h2>").Append(WebUtility.HtmlEncode(task)).Append(' ').Append(group.HandoffSequence.ToString(CultureInfo.InvariantCulture))
                .Append(" - ").Append(Number(group.EstimatedWalkDistanceMeters)).Append(" m</h2><table>").Append(Row("th", headers));
            foreach (var line in group.Lines)
            {
                _ = html.Append(Row("td", Cells(line, orders)));
            }

            _ = html.Append("</table>");
        }

        return new PickListDocument(Wave: null, html.Append("</body></html>").ToString(), default, fileName);
    }
}
