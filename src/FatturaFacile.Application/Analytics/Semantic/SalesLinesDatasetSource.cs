// <copyright file="SalesLinesDatasetSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>The lines of posted sales invoices and credit notes, in the accounting currency.</summary>
/// <param name="invoices">The invoices.</param>
/// <param name="items">The lines.</param>
/// <param name="loader">The shared reader.</param>
public sealed class SalesLinesDatasetSource(IRepository<Invoice> invoices, IRepository<InvoiceItem> items, SemanticLoader loader) : ISemanticSource
{
    /// <inheritdoc/>
    public SemanticDataset Dataset { get; } = new(
        "sales_lines",
        "Sales lines",
        "Lines of posted sales invoices and credit notes (credit notes subtract), in the accounting currency. Proformas, drafts and void documents are not included.",
        "invoicing",
        "date",
        [
            new("date", "Invoice date", SemanticFieldTypes.Date, "invoice_date"),
            new("customer", "Customer"),
            new("customer_country", "Customer country"),
            new("invoice_number", "Invoice number"),
            new("invoice_type", "Document type", LabelKey: "document_type"),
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
            .ReadAsync(invoices, i => i.PostedAt != null && i.InvoiceType != InvoiceTypes.Proforma && i.Date >= from && i.Date <= to, cancellationToken)
            .ConfigureAwait(false);
        var documents = found.Where(i => !SalesDatasetSource.IsVoid(i)).ToDictionary(i => i.Id);
        var ids = documents.Keys.ToList();
        var lines = await SemanticLoader.ReadAsync(items, l => ids.Contains(l.InvoiceId), cancellationToken).ConfigureAwait(false);
        var contacts = await loader.ContactsAsync(documents.Values.Select(i => i.ContactId), cancellationToken).ConfigureAwait(false);
        var rows = new List<IReadOnlyDictionary<string, object?>>(lines.Count);
        foreach (var line in lines)
        {
            var invoice = documents[line.InvoiceId];
            if (KpiAmounts.Factor(invoice.Currency, invoice.ExchangeRate, accounting) is not { } rate)
            {
                continue;
            }

            var contact = contacts.GetValueOrDefault(invoice.ContactId);
            rows.Add(SemanticRows.Row(
                ("date", invoice.Date),
                ("customer", contact?.DisplayName),
                ("customer_country", contact?.Country),
                ("invoice_number", invoice.InvoiceNumber),
                ("invoice_type", invoice.InvoiceType),
                ("description", line.Description),
                ("tax_rate", line.TaxRate),
                ("uom", line.Uom),
                ("line_total", IssuedInvoices.SignedAmount(invoice, line.LineTotal) * rate),
                ("quantity", IssuedInvoices.SignedAmount(invoice, line.Quantity)),
                ("average_unit_price", line.UnitPrice * rate),
                ("line_count", null)));
        }

        return rows;
    }
}
