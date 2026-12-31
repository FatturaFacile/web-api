// <copyright file="SalesDatasetSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>Posted sales invoices and credit notes (credit notes subtract); proformas and void documents are left out.</summary>
/// <param name="invoices">The invoices.</param>
/// <param name="loader">The shared reader.</param>
public sealed class SalesDatasetSource(IRepository<Invoice> invoices, SemanticLoader loader) : ISemanticSource
{
    /// <inheritdoc/>
    public SemanticDataset Dataset { get; } = new(
        "sales",
        "Sales",
        "Posted sales invoices and credit notes (credit notes subtract). Proformas, drafts and void documents are not included.",
        "invoicing",
        "date",
        [
            new("date", "Invoice date", SemanticFieldTypes.Date, "invoice_date"),
            new("customer", "Customer"),
            new("customer_country", "Customer country"),
            new("invoice_type", "Document type", LabelKey: "document_type"),
            new("payment_status", "Payment status"),
            new("currency", "Document currency", LabelKey: "document_currency"),
            new("invoice_number", "Invoice number"),
        ],
        [
            new("net_amount", "Net amount", MeasureUnits.Currency),
            new("tax_amount", "Tax amount", MeasureUnits.Currency),
            new("gross_amount", "Gross amount", MeasureUnits.Currency),
            new("average_net_amount", "Average net amount per document", MeasureUnits.Currency, MeasureAggregation.Average),
            new("document_count", "Documents", MeasureUnits.Count, MeasureAggregation.Count),
        ]);

    /// <summary>Whether a document was cancelled or voided.</summary>
    /// <param name="invoice">The document.</param>
    /// <returns><see langword="true"/> when it does not count.</returns>
    public static bool IsVoid(Invoice invoice)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return string.Equals(invoice.Status, "cancelled", StringComparison.Ordinal) || string.Equals(invoice.Status, "void", StringComparison.Ordinal);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<IReadOnlyDictionary<string, object?>>> LoadAsync(PeriodWindow? window, CancellationToken cancellationToken)
    {
        var accounting = await loader.CurrencyAsync(cancellationToken).ConfigureAwait(false);
        var (from, to) = SemanticRows.Bounds(window);
        var found = await SemanticLoader
            .ReadAsync(invoices, i => i.PostedAt != null && i.InvoiceType != InvoiceTypes.Proforma && i.Date >= from && i.Date <= to, cancellationToken)
            .ConfigureAwait(false);
        var contacts = await loader.ContactsAsync(found.Select(i => i.ContactId), cancellationToken).ConfigureAwait(false);
        var rows = new List<IReadOnlyDictionary<string, object?>>(found.Count);
        foreach (var invoice in found)
        {
            if (IsVoid(invoice) || KpiAmounts.Factor(invoice.Currency, invoice.ExchangeRate, accounting) is not { } rate)
            {
                continue;
            }

            var contact = contacts.GetValueOrDefault(invoice.ContactId);
            var net = IssuedInvoices.SignedAmount(invoice, invoice.TotalNet) * rate;
            rows.Add(SemanticRows.Row(
                ("date", invoice.Date),
                ("customer", contact?.DisplayName),
                ("customer_country", contact?.Country),
                ("invoice_type", invoice.InvoiceType),
                ("payment_status", invoice.PaymentStatus),
                ("currency", invoice.Currency.ToUpperInvariant()),
                ("invoice_number", invoice.InvoiceNumber),
                ("net_amount", net),
                ("tax_amount", IssuedInvoices.SignedAmount(invoice, invoice.TotalTax) * rate),
                ("gross_amount", IssuedInvoices.SignedAmount(invoice, invoice.TotalGross) * rate),
                ("average_net_amount", net),
                ("document_count", null)));
        }

        return rows;
    }
}
