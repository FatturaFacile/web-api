// <copyright file="PurchasesDatasetSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>Supplier invoices posted to the ledger; credit notes (TD04) subtract.</summary>
/// <param name="invoices">The supplier invoices.</param>
/// <param name="loader">The shared reader.</param>
public sealed class PurchasesDatasetSource(IRepository<PassiveInvoice> invoices, SemanticLoader loader) : ISemanticSource
{
    private const string CreditNote = "TD04";

    /// <inheritdoc/>
    public SemanticDataset Dataset { get; } = new(
        "purchases",
        "Purchases",
        "Supplier invoices posted to the ledger; credit notes (TD04) subtract.",
        "procurement",
        "date",
        [
            new("date", "Invoice date", SemanticFieldTypes.Date, "invoice_date"),
            new("supplier", "Supplier"),
            new("supplier_country", "Supplier country"),
            new("document_type", "Document type"),
            new("payment_status", "Payment status"),
            new("currency", "Document currency", LabelKey: "document_currency"),
        ],
        [
            new("net_amount", "Net amount", MeasureUnits.Currency),
            new("tax_amount", "Tax amount", MeasureUnits.Currency),
            new("document_count", "Documents", MeasureUnits.Count, MeasureAggregation.Count),
        ]);

    /// <summary>A signed amount of a supplier document.</summary>
    /// <param name="document">The document.</param>
    /// <param name="amount">The amount.</param>
    /// <returns>The amount, negative on a credit note.</returns>
    public static decimal Sign(PassiveInvoice document, decimal amount)
    {
        ArgumentNullException.ThrowIfNull(document);
        return string.Equals(document.DocumentType, CreditNote, StringComparison.Ordinal) ? -Math.Abs(amount) : amount;
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<IReadOnlyDictionary<string, object?>>> LoadAsync(PeriodWindow? window, CancellationToken cancellationToken)
    {
        var accounting = await loader.CurrencyAsync(cancellationToken).ConfigureAwait(false);
        var (from, to) = SemanticRows.Bounds(window);
        var found = await SemanticLoader
            .ReadAsync(invoices, i => i.GlJournalEntryId != null && i.Date >= from && i.Date <= to, cancellationToken)
            .ConfigureAwait(false);
        var contacts = await loader.ContactsAsync(found.Select(i => i.SupplierId), cancellationToken).ConfigureAwait(false);
        var rows = new List<IReadOnlyDictionary<string, object?>>(found.Count);
        foreach (var document in found)
        {
            if (KpiAmounts.Factor(document.Currency, document.ExchangeRate, accounting) is not { } rate)
            {
                continue;
            }

            var contact = contacts.GetValueOrDefault(document.SupplierId);
            rows.Add(SemanticRows.Row(
                ("date", document.Date),
                ("supplier", contact?.DisplayName),
                ("supplier_country", contact?.Country),
                ("document_type", document.DocumentType),
                ("payment_status", document.PaymentStatus),
                ("currency", document.Currency.ToUpperInvariant()),
                ("net_amount", Sign(document, document.TotalNet) * rate),
                ("tax_amount", Sign(document, document.TotalTax) * rate),
                ("document_count", null)));
        }

        return rows;
    }
}
