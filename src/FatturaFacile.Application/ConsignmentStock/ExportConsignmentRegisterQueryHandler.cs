// <copyright file="ExportConsignmentRegisterQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Common.Export;
using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.VatCompliance;
using MediatR;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Handles <see cref="ExportConsignmentRegisterQuery"/>.
/// </summary>
/// <param name="sender">The sender.</param>
/// <param name="renderer">The renderer.</param>
/// <param name="texts">The texts.</param>
/// <param name="clock">The clock.</param>
public sealed class ExportConsignmentRegisterQueryHandler(
    ISender sender,
    ITabularPdfRenderer renderer,
    ConsignmentTexts texts,
    IDateTimeProvider clock)
    : IRequestHandler<ExportConsignmentRegisterQuery, LedgerExportFile>
{
    private const int MaxRows = 10000;

    private static readonly string[] Columns =
    [
        "entry_number", "entry_date", "movement_type", "partner", "partner_vat_number", "partner_country", "ddt_number", "ddt_date", "product",
        "batch_or_serial_number", "quantity_loaded", "quantity_unloaded", "quantity_returned", "invoice_reference", "intrastat_section",
    ];

    /// <inheritdoc/>
    public Task<LedgerExportFile> Handle(ExportConsignmentRegisterQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IReadOnlyList<string> Cells(ConsignmentRegisterEntryDto entry) =>
    [
        entry.EntryNumber.ToString(CultureInfo.InvariantCulture),
        Day(entry.EntryDate),
        entry.MovementType,
        Safe(entry.PartnerName),
        Safe(entry.PartnerVatNumber),
        Safe(entry.PartnerCountry),
        Safe(entry.DdtNumber),
        entry.DdtDate is { } date ? Day(date) : string.Empty,
        Safe(entry.ProductName),
        Safe(entry.BatchOrSerialNumber),
        entry.QuantityLoaded.ToString("0.####", CultureInfo.InvariantCulture),
        entry.QuantityUnloaded.ToString("0.####", CultureInfo.InvariantCulture),
        entry.QuantityReturned.ToString("0.####", CultureInfo.InvariantCulture),
        Safe(entry.InvoiceReference),
        entry.IntrastatSection ?? string.Empty,
    ];

    private static string Day(DateOnly value) => value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    /// <summary>A spreadsheet must not execute a cell as a formula.</summary>
    /// <param name="cell">The text.</param>
    /// <returns>The safe text.</returns>
    private static string Safe(string? cell) => cell is { Length: > 0 } && cell[0] is '=' or '+' or '-' or '@' ? "'" + cell : cell ?? string.Empty;

    private async Task<LedgerExportFile> HandleCoreAsync(ExportConsignmentRegisterQuery request, CancellationToken cancellationToken)
    {
        var page = await sender.Send(request.Filter with { Page = 1, PerPage = MaxRows }, cancellationToken).ConfigureAwait(false);
        var rows = page.Items.Select(Cells).ToList();
        var name = "consignment-register-" + clock.UtcNow.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);
        if (string.Equals(request.Format, "pdf", StringComparison.Ordinal))
        {
            var headers = new List<string>();
            foreach (var column in Columns)
            {
                headers.Add(await texts.TextAsync("REGISTER.COL_" + column.ToUpperInvariant(), cancellationToken).ConfigureAwait(false));
            }

            var title = await texts.TextAsync("REGISTER.TITLE", cancellationToken).ConfigureAwait(false);
            var basis = await texts.TextAsync("REGISTER.LEGAL_BASIS", cancellationToken).ConfigureAwait(false);
            var bytes = await renderer.RenderAsync(new TabularPdfDocument(title, basis, headers, rows, []), 1, cancellationToken).ConfigureAwait(false);
            return new LedgerExportFile(bytes, "application/pdf", name + ".pdf");
        }

        var csv = new CsvBuilder();
        csv.Row([.. Columns]);
        foreach (var row in rows)
        {
            csv.Row([.. row]);
        }

        byte[] content = [.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(csv.ToString())];
        return new LedgerExportFile(content, "text/csv; charset=utf-8", name + ".csv");
    }
}
