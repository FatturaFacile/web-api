// <copyright file="AsnDocuments.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Application.VatCompliance;
using FatturaFacile.Application.Wms.LoadUnits;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierPortals;
using ITabularPdfRenderer = FatturaFacile.Application.Common.Interfaces.ITabularPdfRenderer;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// The printable documents of a shipping notice: the packing list and the sheet of GS1-128 SSCC labels, in the language of
/// the request.
/// </summary>
/// <param name="reader">Reads the notices.</param>
/// <param name="renderer">Renders the tables.</param>
/// <param name="translator">The translations.</param>
/// <param name="tenants">The companies, for the name of the buyer.</param>
public sealed class AsnDocuments(AsnReader reader, ITabularPdfRenderer renderer, ITranslator translator, IRepository<Tenant> tenants)
{
    /// <summary>Prints the packing list or the labels of a notice.</summary>
    /// <param name="asn">The notice.</param>
    /// <param name="labels">Whether the SSCC labels are wanted.</param>
    /// <param name="sscc">The only unit to print a label for.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF file.</returns>
    public Task<RfqFile> RenderAsync(SupplierAsn asn, bool labels, string? sscc, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(asn);
        return RenderCoreAsync(asn, labels, string.IsNullOrWhiteSpace(sscc) ? null : SupplierSscc.Normalize(sscc), cancellationToken);
    }

    private static string Slug(string number) => new([.. number.Select(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '-' ? c : '-')]);

    private async Task<RfqFile> RenderCoreAsync(SupplierAsn asn, bool labels, string? sscc, CancellationToken cancellationToken)
    {
        var notice = await reader.ReadOneAsync(asn, cancellationToken).ConfigureAwait(false);
        var tenant = asn.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var buyer = tenant?.Name ?? string.Empty;
        var bytes = labels
            ? await LabelsAsync(notice, buyer, sscc, cancellationToken).ConfigureAwait(false)
            : await PackingListAsync(notice, buyer, cancellationToken).ConfigureAwait(false);
        var name = (labels ? "sscc-labels-" : "packing-list-") + Slug(notice.AsnNumber) + ".pdf";
        return new RfqFile(name, "application/pdf", bytes);
    }

    private async Task<string> TextAsync(string key, string fallback, CancellationToken cancellationToken) =>
        await translator.TranslateAsync("supplier_portal.asn_pdf." + key, cancellationToken: cancellationToken).ConfigureAwait(false) ?? fallback;

    private async Task<ReadOnlyMemory<byte>> PackingListAsync(AsnDto notice, string buyer, CancellationToken cancellationToken)
    {
        var lines = notice.Lines.ToDictionary(l => l.Id);
        var rows = notice.Lines
            .Select(l => Row("-", l, l.QuantityShipped))
            .Concat(notice.LogisticUnits.SelectMany(u => u.Lines.Select(p => Row(u.Sscc, lines[p.AsnLineId], p.Quantity))))
            .ToList();
        var subtitle = string.Join(
            " | ",
            buyer,
            notice.SupplierName,
            await TextAsync("order", "Order", cancellationToken).ConfigureAwait(false) + " " + notice.PurchaseOrder?.OrderNumber,
            await TextAsync("delivery_note", "Delivery note", cancellationToken).ConfigureAwait(false) + " " + notice.SupplierDdtNumber,
            notice.ShipDate.ToString("O", CultureInfo.InvariantCulture));
        var document = new TabularPdfDocument(
            await TextAsync("packing_list", "Packing list", cancellationToken).ConfigureAwait(false) + " " + notice.AsnNumber,
            subtitle,
            [
                "SSCC",
                await TextAsync("line", "Line", cancellationToken).ConfigureAwait(false),
                await TextAsync("article", "Article", cancellationToken).ConfigureAwait(false),
                await TextAsync("description", "Description", cancellationToken).ConfigureAwait(false),
                await TextAsync("quantity", "Quantity", cancellationToken).ConfigureAwait(false),
                await TextAsync("lot", "Lot", cancellationToken).ConfigureAwait(false),
            ],
            rows,
            [
                await TextAsync("packages", "Packages", cancellationToken).ConfigureAwait(false) + ": " + (notice.PackagesCount?.ToString(CultureInfo.InvariantCulture) ?? "-"),
                await TextAsync("gross_weight", "Gross weight (kg)", cancellationToken).ConfigureAwait(false) + ": " + (notice.GrossWeightKg ?? "-"),
            ]);
        return await renderer.RenderAsync(document, 1, cancellationToken).ConfigureAwait(false);

        static IReadOnlyList<string> Row(string unit, AsnLineDto line, string quantity) =>
        [
            unit,
            line.LineNumber.ToString(CultureInfo.InvariantCulture),
            line.ItemSku ?? string.Empty,
            line.Description ?? string.Empty,
            quantity + " " + line.Uom,
            line.SupplierLotNumber ?? string.Empty,
        ];
    }

    private async Task<ReadOnlyMemory<byte>> LabelsAsync(AsnDto notice, string buyer, string? sscc, CancellationToken cancellationToken)
    {
        var units = notice.LogisticUnits.Where(u => sscc is null || string.Equals(u.Sscc, sscc, StringComparison.Ordinal)).ToList();
        if (units.Count == 0)
        {
            throw SupplierPortalErrors.Invalid("asn_no_units", "sscc", "The notice has no logistic unit to print a label for.");
        }

        var order = await TextAsync("order", "Order", cancellationToken).ConfigureAwait(false);
        var note = await TextAsync("delivery_note", "Delivery note", cancellationToken).ConfigureAwait(false);
        var weight = await TextAsync("gross_weight", "Gross weight (kg)", cancellationToken).ConfigureAwait(false);
        var lines = notice.Lines.ToDictionary(l => l.Id);
        var pages = units.Select(unit =>
        {
            var content = new StringBuilder();
            var y = LabelPdfDocument.PageHeight - 40;
            LabelPdfDocument.Text(content, 18, y, buyer);
            List<string> texts =
            [
                notice.SupplierName ?? string.Empty,
                notice.AsnNumber,
                order + " " + notice.PurchaseOrder?.OrderNumber,
                note + " " + notice.SupplierDdtNumber,
                weight + ": " + (unit.GrossWeightKg ?? "-"),
                .. unit.Lines.Take(10).Select(p => lines[p.AsnLineId].ItemSku + " x " + p.Quantity),
            ];
            foreach (var text in texts)
            {
                y -= 16;
                LabelPdfDocument.Text(content, 11, y, text);
            }

            LabelPdfDocument.Barcode(content, unit.Sscc, 110, 70);
            LabelPdfDocument.Text(content, 14, 22, "(00) " + unit.Sscc);
            return content.ToString();
        }).ToList();
        return LabelPdfDocument.WritePages(pages);
    }
}
