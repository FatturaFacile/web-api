// <copyright file="PurchaseLinesDatasetSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>The lines of supplier invoices posted to the ledger.</summary>
/// <param name="invoices">The supplier invoices.</param>
/// <param name="lines">The lines.</param>
/// <param name="loader">The shared reader.</param>
public sealed class PurchaseLinesDatasetSource(
    IRepository<PassiveInvoice> invoices,
    IRepository<PassiveInvoiceLine> lines,
    SemanticLoader loader) : ISemanticSource
{
    /// <inheritdoc/>
    public SemanticDataset Dataset { get; } = new(
        "purchase_lines",
        "Purchase lines",
        "Lines of supplier invoices posted to the ledger; credit notes (TD04) subtract.",
        "procurement",
        "date",
        [
            new("date", "Invoice date", SemanticFieldTypes.Date, "invoice_date"),
            new("supplier", "Supplier"),
            new("supplier_country", "Supplier country"),
            new("invoice_number", "Invoice number"),
            new("description", "Line description", LabelKey: "line_description"),
            new("tax_rate", "Tax rate", SemanticFieldTypes.Number),
            new("uom", "Unit of measure"),
        ],
        [
            new("line_total", "Line total (net)", MeasureUnits.Currency),
            new("quantity", "Quantity", MeasureUnits.Quantity),
            new("average_unit_price", "Average unit price", MeasureUnits.Currency, MeasureAggregation.Average),
            new("line_count", "Lines", MeasureUnits.Count, MeasureAggregation.Count),
        ]);

    /// <inheritdoc/>
    public async Task<IReadOnlyList<IReadOnlyDictionary<string, object?>>> LoadAsync(PeriodWindow? window, CancellationToken cancellationToken)
    {
        var accounting = await loader.CurrencyAsync(cancellationToken).ConfigureAwait(false);
        var (from, to) = SemanticRows.Bounds(window);
        var found = await SemanticLoader
            .ReadAsync(invoices, i => i.GlJournalEntryId != null && i.Date >= from && i.Date <= to, cancellationToken)
            .ConfigureAwait(false);
        var documents = found.ToDictionary(i => i.Id);
        var ids = documents.Keys.ToList();
        var details = await SemanticLoader.ReadAsync(lines, l => ids.Contains(l.PassiveInvoiceId), cancellationToken).ConfigureAwait(false);
        var contacts = await loader.ContactsAsync(found.Select(i => i.SupplierId), cancellationToken).ConfigureAwait(false);
        var rows = new List<IReadOnlyDictionary<string, object?>>(details.Count);
        foreach (var line in details)
        {
            var document = documents[line.PassiveInvoiceId];
            if (KpiAmounts.Factor(document.Currency, document.ExchangeRate, accounting) is not { } rate)
            {
                continue;
            }

            var contact = contacts.GetValueOrDefault(document.SupplierId);
            rows.Add(SemanticRows.Row(
                ("date", document.Date),
                ("supplier", contact?.DisplayName),
                ("supplier_country", contact?.Country),
                ("invoice_number", document.InvoiceNumber),
                ("description", line.Description),
                ("tax_rate", line.TaxRate),
                ("uom", line.UnitOfMeasure),
                ("line_total", PurchasesDatasetSource.Sign(document, line.LineTotal) * rate),
                ("quantity", PurchasesDatasetSource.Sign(document, line.Quantity ?? 0m)),
                ("average_unit_price", line.UnitPrice * rate),
                ("line_count", null)));
        }

        return rows;
    }
}
