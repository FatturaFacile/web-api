// <copyright file="ReceivableLedgerReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// Builds the receivables ledger of a customer (Laravel "ReceivableItemService::ledger"): every open item is a debit on its
/// issue date and every live allocation is a credit (a debit adjustment is a debit) on its value date, with a running balance.
/// </summary>
/// <param name="items">The open items.</param>
/// <param name="settlements">The allocations.</param>
public sealed class ReceivableLedgerReader(IRepository<ReceivableOpenItem> items, IRepository<ReceivableSettlement> settlements)
{
    private const string DocumentKind = "document";

    /// <summary>
    /// Builds the ledger of a customer; the open items must have been synchronized with the invoices.
    /// </summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="filter">The filters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The movements of the requested period and the closing balance of the whole ledger.</returns>
    public Task<ReceivableLedgerDto> LoadAsync(Guid customerId, ReceivableLedgerFilter filter, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filter);
        return LoadCoreAsync(customerId, filter, cancellationToken);
    }

    private static bool SameOrAny(string? wanted, string actual) =>
        wanted is null || string.Equals(wanted, actual, StringComparison.Ordinal);

    private static bool Matches(ReceivableOpenItem item, ReceivableLedgerFilter filter) =>
        SameOrAny(filter.DocumentType, item.DocumentType) && SameOrAny(filter.Currency, item.Currency) && SameOrAny(filter.Status, item.Status);

    private async Task<ReceivableLedgerDto> LoadCoreAsync(Guid customerId, ReceivableLedgerFilter filter, CancellationToken cancellationToken)
    {
        var all = await items.ListAsync(i => i.CustomerId == customerId, cancellationToken).ConfigureAwait(false);
        List<ReceivableOpenItem> rows = [.. all.Where(i => Matches(i, filter))];
        var ids = rows.ConvertAll(i => i.Id);
        var allocations = await settlements.ListAsync(s => ids.Contains(s.ReceivableItemId) && s.ReversedAt == null, cancellationToken).ConfigureAwait(false);
        List<LedgerMovement> movements = [];
        foreach (var item in rows)
        {
            movements.Add(new LedgerMovement(
                item.IssueDate,
                item.IssueDate,
                DocumentKind,
                item.DocumentType,
                item.DocumentNumber ?? string.Empty,
                item.Id,
                AllocationId: null,
                item.Currency,
                item.OriginalAmount,
                0m,
                item.DueDate,
                item.Status,
                0m));
            foreach (var allocation in allocations.Where(s => s.ReceivableItemId == item.Id).OrderBy(s => s.ValueDate))
            {
                var negative = allocation.Amount < 0m;
                movements.Add(new LedgerMovement(
                    allocation.ValueDate,
                    allocation.ValueDate,
                    allocation.SourceType,
                    allocation.SourceType,
                    allocation.SourceReference ?? item.DocumentNumber ?? string.Empty,
                    item.Id,
                    allocation.Id,
                    item.Currency,
                    negative ? Math.Abs(allocation.Amount) : 0m,
                    negative ? 0m : allocation.Amount,
                    DueDate: null,
                    item.Status,
                    0m));
            }
        }

        var running = 0m;
        List<LedgerMovementDto> result = [];
        foreach (var movement in movements
            .OrderBy(m => m.Date)
            .ThenBy(m => string.Equals(m.Kind, DocumentKind, StringComparison.Ordinal) ? 0 : 1)
            .ThenBy(m => m.Reference, StringComparer.Ordinal))
        {
            running = ReceivablesMath.Round(running + movement.Debit - movement.Credit);
            if ((filter.From is { } from && movement.Date < from) || (filter.To is { } to && movement.Date > to))
            {
                continue;
            }

            result.Add(ReceivableProjection.ToDto(movement with { Balance = running }));
        }

        return new ReceivableLedgerDto(result, running);
    }
}
