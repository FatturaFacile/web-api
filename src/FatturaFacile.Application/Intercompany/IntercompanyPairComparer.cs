// <copyright file="IntercompanyPairComparer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Writes the figures of a pair on an item and classifies it.
/// </summary>
/// <param name="rates">The group currency conversion.</param>
/// <param name="settings">The group settings.</param>
public sealed class IntercompanyPairComparer(IntercompanyGroupRates rates, IntercompanySettingsStore settings)
{
    /// <summary>Writes the counterpart on an item.</summary>
    /// <param name="item">The item.</param>
    /// <param name="passive">The supplier document.</param>
    public static void Fill(IntercompanyReconciliationItem item, PassiveInvoice passive)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(passive);
        item.BDocumentId = passive.Id;
        item.BDocumentNumber = passive.InvoiceNumber;
        item.BDocumentDate = passive.Date;
        item.BCurrency = passive.Currency.ToUpperInvariant();
        item.BAmount = Math.Abs(passive.TotalAmount);
        item.BTax = Math.Abs(passive.TotalTax);
    }

    /// <summary>Reads the settings of a group.</summary>
    /// <param name="group">The group.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settings.</returns>
    public Task<IntercompanyGroupSettings> OptionsAsync(ConsolidationGroup group, CancellationToken cancellationToken) =>
        settings.ForGroupAsync(group, cancellationToken);

    /// <summary>Classifies an item that has an issued document and writes the verdict on it.</summary>
    /// <param name="group">The group.</param>
    /// <param name="options">The group settings.</param>
    /// <param name="item">The item, with its counterpart already written.</param>
    /// <param name="documents">The issued document, its netted amount and the counterpart.</param>
    /// <param name="asOf">The date of the reconciliation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the verdict is written.</returns>
    public Task ApplyAsync(
        ConsolidationGroup group,
        IntercompanyGroupSettings options,
        IntercompanyReconciliationItem item,
        (Invoice Issued, decimal Netted, PassiveInvoice? Received) documents,
        DateOnly asOf,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(group);
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(item);
        return ApplyCoreAsync(group, options, item, documents, asOf, cancellationToken);
    }

    private async Task ApplyCoreAsync(
        ConsolidationGroup group,
        IntercompanyGroupSettings options,
        IntercompanyReconciliationItem item,
        (Invoice Issued, decimal Netted, PassiveInvoice? Received) documents,
        DateOnly asOf,
        CancellationToken cancellationToken)
    {
        var (invoice, netted, passive) = documents;
        var amount = Math.Abs(invoice.TotalGross);
        var issued = new IntercompanyIssuedSide(
            amount,
            Math.Abs(invoice.TotalTax),
            invoice.Currency.ToUpperInvariant(),
            invoice.Date,
            invoice.ExchangeRate,
            IntercompanyDocumentSides.SettlementOf(invoice, netted),
            await rates.ConvertAsync(amount, invoice.Currency, group.GroupCurrency, asOf, cancellationToken).ConfigureAwait(false));
        var received = passive is null
            ? null
            : new IntercompanyReceivedSide(
                Math.Abs(passive.TotalAmount),
                Math.Abs(passive.TotalNet),
                passive.Currency.ToUpperInvariant(),
                passive.Date,
                passive.ExchangeRate,
                IntercompanyDocumentSides.SettlementOf(passive),
                passive.GlJournalEntryId is not null,
                await rates.ConvertAsync(Math.Abs(passive.TotalAmount), passive.Currency, group.GroupCurrency, asOf, cancellationToken).ConfigureAwait(false));
        var verdict = IntercompanyClassifier.Classify(issued, received, asOf, options.AmountTolerance, options.DateToleranceDays);
        item.AnomalyType = verdict.Anomaly;
        item.AnomalyReason = verdict.Reason;
        item.Difference = verdict.Difference;
        item.DifferenceGroupCurrency = verdict.DifferenceGroupCurrency;
    }
}
