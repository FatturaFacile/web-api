// <copyright file="CostLedgerSync.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>
/// Keeps the analytical cost ledger of a project in step with its source documents, idempotently. Every approved cost entry
/// becomes one actual line on its task; every purchase order of the project becomes one committed line holding the quantity
/// still to receive (zero once the order is closed, so a commitment shrinks as goods arrive and never counts twice). Overhead
/// allocations are written by <see cref="OverheadAllocator"/>. Amounts are converted into the company currency at the rate of
/// the posting day.
/// </summary>
/// <param name="entries">The cost entries.</param>
/// <param name="ledger">The ledger lines.</param>
/// <param name="orders">The purchase orders.</param>
/// <param name="items">The purchase order lines.</param>
/// <param name="rates">The currency conversion.</param>
public sealed class CostLedgerSync(
    IRepository<PrjCostEntry> entries,
    IRepository<PrjCostLedgerEntry> ledger,
    IRepository<PurchaseOrder> orders,
    IRepository<PurchaseOrderItem> items,
    LedgerRates rates)
{
    /// <summary>Brings the ledger of a project up to date.</summary>
    /// <param name="project">The project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task SyncAsync(PrjProject project, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(project);
        return SyncCoreAsync(project, cancellationToken);
    }

    private async Task SyncCoreAsync(PrjProject project, CancellationToken cancellationToken)
    {
        var currency = project.Currency.ToUpperInvariant();
        var baseCurrency = await rates.BaseCurrencyAsync(currency, cancellationToken).ConfigureAwait(false);
        var existing = (await ledger.ListAsync(l => l.ProjectId == project.Id, cancellationToken).ConfigureAwait(false))
            .ToDictionary(l => new LedgerKey(l.SourceType, l.SourceDocumentId));
        await SyncActualAsync(project, currency, baseCurrency, existing, cancellationToken).ConfigureAwait(false);
        await SyncCommitmentsAsync(project, currency, baseCurrency, existing, cancellationToken).ConfigureAwait(false);
    }

    private async Task SyncActualAsync(PrjProject project, string currency, string baseCurrency, Dictionary<LedgerKey, PrjCostLedgerEntry> existing, CancellationToken cancellationToken)
    {
        var approved = await entries.ListAsync(e => e.ProjectId == project.Id && e.ApprovalStatus == PrjCostVocabulary.Approved, cancellationToken).ConfigureAwait(false);
        var expected = approved.ToDictionary(e => e.Id.ToString("D"), e => PrjLedgerVocabulary.SourceOfCategory(e.CostCategory), StringComparer.Ordinal);
        var stales = existing.Values
            .Where(l => PrjLedgerVocabulary.CostEntrySources.Contains(l.SourceType, StringComparer.Ordinal)
                && (!expected.TryGetValue(l.SourceDocumentId, out var source) || !string.Equals(source, l.SourceType, StringComparison.Ordinal)))
            .ToList();
        foreach (var stale in stales)
        {
            ledger.Remove(stale);
            _ = existing.Remove(new LedgerKey(stale.SourceType, stale.SourceDocumentId));
        }

        foreach (var entry in approved)
        {
            var rate = await rates.RateAsync(currency, baseCurrency, entry.IncurredDate, cancellationToken).ConfigureAwait(false);
            var amount = FinancialEvm.Round(entry.TotalCost);
            await UpsertAsync(
                project,
                existing,
                PrjLedgerVocabulary.SourceOfCategory(entry.CostCategory),
                entry.Id.ToString("D"),
                line =>
                {
                    line.WbsNodeId = entry.TaskId;
                    line.SourceDocumentReference = entry.CostSourceType;
                    line.CommittedAmount = 0m;
                    line.ActualAmount = amount;
                    line.CurrencyCode = currency;
                    line.ExchangeRate = rate;
                    line.BaseCurrencyCommittedAmount = 0m;
                    line.BaseCurrencyActualAmount = FinancialEvm.Round(amount * rate);
                    line.PostingDate = entry.IncurredDate;
                },
                cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task SyncCommitmentsAsync(PrjProject project, string currency, string baseCurrency, Dictionary<LedgerKey, PrjCostLedgerEntry> existing, CancellationToken cancellationToken)
    {
        var found = await orders.ListAsync(o => o.ProjectId == project.Id, cancellationToken).ConfigureAwait(false);
        foreach (var order in found)
        {
            var open = PrjLedgerVocabulary.OpenOrderStatuses.Contains(order.Status, StringComparer.Ordinal) ? await OpenValueAsync(order.Id, cancellationToken).ConfigureAwait(false) : 0m;
            var orderCurrency = string.IsNullOrWhiteSpace(order.Currency) ? currency : order.Currency.ToUpperInvariant();
            var rate = await rates.RateAsync(orderCurrency, baseCurrency, order.Date, cancellationToken).ConfigureAwait(false);
            await UpsertAsync(
                project,
                existing,
                PrjLedgerVocabulary.PurchaseCommitment,
                order.Id.ToString("D"),
                line =>
                {
                    line.WbsNodeId = null;
                    line.SourceDocumentReference = order.PoNumber ?? order.OrderNumber;
                    line.CommittedAmount = FinancialEvm.Round(open);
                    line.ActualAmount = 0m;
                    line.CurrencyCode = orderCurrency;
                    line.ExchangeRate = rate;
                    line.BaseCurrencyCommittedAmount = FinancialEvm.Round(open * rate);
                    line.BaseCurrencyActualAmount = 0m;
                    line.PostingDate = order.Date;
                },
                cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task<decimal> OpenValueAsync(Guid orderId, CancellationToken cancellationToken)
    {
        var lines = await items.ListAsync(i => i.PurchaseOrderId == orderId, cancellationToken).ConfigureAwait(false);
        return lines.Sum(i => Math.Max(i.Quantity - i.QuantityReceived, 0m) * i.UnitPrice);
    }

    private async Task UpsertAsync(PrjProject project, Dictionary<LedgerKey, PrjCostLedgerEntry> existing, string sourceType, string documentId, Action<PrjCostLedgerEntry> fill, CancellationToken cancellationToken)
    {
        if (existing.TryGetValue(new LedgerKey(sourceType, documentId), out var found))
        {
            fill(found);
            ledger.Update(found);
            return;
        }

        var line = new PrjCostLedgerEntry { ProjectId = project.Id, SourceType = sourceType, SourceDocumentId = documentId };
        fill(line);
        line.AssignCompany(project.CompanyId);
        await ledger.AddAsync(line, cancellationToken).ConfigureAwait(false);
        existing[new LedgerKey(sourceType, documentId)] = line;
    }

    private readonly record struct LedgerKey(string SourceType, string SourceDocumentId);
}
