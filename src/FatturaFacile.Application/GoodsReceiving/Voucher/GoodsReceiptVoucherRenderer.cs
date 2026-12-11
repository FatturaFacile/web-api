// <copyright file="GoodsReceiptVoucherRenderer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Export;

namespace FatturaFacile.Application.GoodsReceiving.Voucher;

/// <summary>
/// Renders an internal goods receipt voucher as a PDF in the language of the request (Laravel "GoodsReceiptVoucherService::pdf"). The
/// labels come from the backend dictionary ("goods_receiving.voucher"); a label that no locale of the chain holds is written in
/// English. The document is plain text in Helvetica (see <see cref="SimplePdfWriter"/>).
/// </summary>
/// <param name="translator">The translator of the labels.</param>
public sealed class GoodsReceiptVoucherRenderer(ITranslator translator)
{
    /// <summary>The group of the labels in the dictionary.</summary>
    public const string LabelGroup = "goods_receiving.voucher";

    private const string DateFormat = "yyyy-MM-dd";

    private static readonly Dictionary<string, string> English = new(StringComparer.Ordinal)
    {
        ["title"] = "Goods receipt voucher",
        ["status"] = "Status",
        ["purchase_order"] = "Purchase order",
        ["supplier"] = "Supplier",
        ["warehouse"] = "Warehouse",
        ["ddt"] = "Supplier delivery note",
        ["arrival"] = "Arrival date",
        ["carrier"] = "Carrier",
        ["tracking_number"] = "Tracking number",
        ["packages"] = "Packages",
        ["notes"] = "Notes",
        ["line"] = "Line",
        ["sku"] = "SKU",
        ["description"] = "Description",
        ["ordered"] = "Ordered",
        ["received"] = "Received",
        ["accepted"] = "Accepted",
        ["quarantined"] = "Quarantine",
        ["rejected"] = "Rejected",
        ["location"] = "Location",
        ["lot"] = "Lot",
        ["serial"] = "Serial",
        ["expiry"] = "Expiry",
    };

    /// <summary>Gets the name of the file a voucher is offered under.</summary>
    /// <param name="receiptNumber">The receipt number.</param>
    /// <returns>The file name.</returns>
    public static string FileNameOf(string receiptNumber)
    {
        ArgumentNullException.ThrowIfNull(receiptNumber);
        return receiptNumber + ".pdf";
    }

    /// <summary>Renders a voucher.</summary>
    /// <param name="voucher">The voucher.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bytes of the PDF file.</returns>
    public Task<byte[]> RenderAsync(GoodsReceiptVoucherDto voucher, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(voucher);
        return RenderCoreAsync(voucher, cancellationToken);
    }

    private static string Day(DateOnly? date) => date?.ToString(DateFormat, CultureInfo.InvariantCulture) ?? string.Empty;

    private static string Number(decimal value) => value.ToString("0.####", CultureInfo.InvariantCulture);

    private async Task<byte[]> RenderCoreAsync(GoodsReceiptVoucherDto voucher, CancellationToken cancellationToken)
    {
        async Task<string> T(string key) =>
            await translator.TranslateAsync($"{LabelGroup}.{key}", locale: null, parameters: null, cancellationToken).ConfigureAwait(false) ?? English.GetValueOrDefault(key, key);

        var lines = new List<string>
        {
            $"{await T("status").ConfigureAwait(false)}: {voucher.Status}",
            $"{await T("purchase_order").ConfigureAwait(false)}: {voucher.PurchaseOrderNumber}",
            $"{await T("supplier").ConfigureAwait(false)}: {voucher.Supplier.Code} {voucher.Supplier.Name}".TrimEnd(),
            $"{await T("warehouse").ConfigureAwait(false)}: {voucher.Warehouse?.Code} {voucher.Warehouse?.Name}".TrimEnd(),
            $"{await T("ddt").ConfigureAwait(false)}: {voucher.SupplierDdtNumber} {Day(voucher.SupplierDdtDate)}".TrimEnd(),
            $"{await T("arrival").ConfigureAwait(false)}: {Day(voucher.PhysicalArrivalDate)}",
            $"{await T("carrier").ConfigureAwait(false)}: {voucher.CarrierName} {voucher.TrackingNumber}".TrimEnd(),
            $"{await T("packages").ConfigureAwait(false)}: {voucher.PackageCount.ToString(CultureInfo.InvariantCulture)} ({voucher.PackageCondition}) {voucher.PackageConditionNotes}".TrimEnd(),
            string.Empty,
            string.Join(
                " | ",
                await T("line").ConfigureAwait(false),
                await T("sku").ConfigureAwait(false),
                await T("description").ConfigureAwait(false),
                await T("ordered").ConfigureAwait(false),
                await T("received").ConfigureAwait(false),
                await T("accepted").ConfigureAwait(false),
                await T("quarantined").ConfigureAwait(false),
                await T("rejected").ConfigureAwait(false),
                await T("location").ConfigureAwait(false)),
        };
        foreach (var line in voucher.Lines)
        {
            lines.Add(string.Join(
                " | ",
                line.LineNumber.ToString(CultureInfo.InvariantCulture),
                line.Sku ?? string.Empty,
                line.Description ?? string.Empty,
                Number(line.OrderedQuantity),
                Number(line.ReceivedQuantity),
                Number(line.AcceptedQuantity),
                Number(line.QuarantinedQuantity),
                Number(line.RejectedQuantity),
                line.DestinationLocation ?? string.Empty));
            foreach (var part in line.Tracking)
            {
                lines.Add($"    {await T("lot").ConfigureAwait(false)} {part.LotNumber} {await T("serial").ConfigureAwait(false)} {part.SerialNumber} {await T("expiry").ConfigureAwait(false)} {Day(part.ExpirationDate)} x {Number(part.Quantity)} {part.StorageLocation}".TrimEnd());
            }
        }

        if (!string.IsNullOrWhiteSpace(voucher.Notes))
        {
            lines.Add(string.Empty);
            lines.Add($"{await T("notes").ConfigureAwait(false)}: {voucher.Notes}");
        }

        return SimplePdfWriter.Write($"{await T("title").ConfigureAwait(false)} {voucher.ReceiptNumber}", lines);
    }
}
