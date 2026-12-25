// <copyright file="ResponsibilityLedger.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResponsibilityCenters;

namespace FatturaFacile.Application.ResponsibilityCenters;

/// <summary>
/// Reads the profit and loss of the centers: revenue and costs from the controlling ledger of the linked cost centers, plus the
/// internal transfers. A center includes its descendants.
/// </summary>
/// <param name="centers">The centers.</param>
/// <param name="entries">The controlling ledger.</param>
/// <param name="transfers">The transfers.</param>
/// <param name="executor">The query executor.</param>
/// <param name="clock">The clock.</param>
public sealed class ResponsibilityLedger(
    IRepository<ResponsibilityCenter> centers,
    IRepository<ControllingLedgerEntry> entries,
    IRepository<InternalTransfer> transfers,
    IQueryExecutor executor,
    IDateTimeProvider clock)
{
    /// <summary>Gets the profit and loss of one center and of its direct children.</summary>
    /// <param name="id">The center.</param>
    /// <param name="from">The first day; 1 January of the year of the last day by default.</param>
    /// <param name="to">The last day; today by default.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The profit and loss.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">When the tenant has no such center.</exception>
    public async Task<CenterPnlDto> PnlAsync(Guid id, DateOnly? from, DateOnly? to, CancellationToken cancellationToken)
    {
        var period = Period(from, to);
        var book = await LoadAsync(period, cancellationToken).ConfigureAwait(false);
        var center = book.Centers.FirstOrDefault(c => c.Id == id) ?? throw ResponsibilityCenterErrors.CenterNotFound();
        return new CenterPnlDto(
            Ref(center),
            period,
            book.Scorecard(center),
            [.. book.Centers.Where(c => c.ParentId == id).Select(c => new CenterScorecardDto(Ref(c), book.Scorecard(c)))]);
    }

    /// <summary>Gets the profit and loss of every center.</summary>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rows by code.</returns>
    public async Task<IReadOnlyList<CenterScorecardDto>> OverviewAsync(DateOnly? from, DateOnly? to, CancellationToken cancellationToken)
    {
        var book = await LoadAsync(Period(from, to), cancellationToken).ConfigureAwait(false);
        return [.. book.Centers.Select(c => new CenterScorecardDto(Ref(c), book.Scorecard(c)))];
    }

    private static CenterRefDto Ref(ResponsibilityCenter c) => new(c.Id, c.Code, c.Name, c.CenterType, c.Currency, c.ParentId);

    private PeriodDto Period(DateOnly? from, DateOnly? to)
    {
        var last = to ?? DateOnly.FromDateTime(clock.UtcNow);
        return new PeriodDto(from ?? new DateOnly(last.Year, 1, 1), last);
    }

    private async Task<ResponsibilityBook> LoadAsync(PeriodDto period, CancellationToken cancellationToken)
    {
        var (from, to) = (period.From, period.To);
        var all = (await centers.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false))
            .OrderBy(c => c.Code, StringComparer.Ordinal).ToList();
        Guid?[] linked = [.. all.Select(c => c.AnalyticalCostCenterId).Where(id => id is not null)];
        var postings = await executor.ToListAsync(
            entries.Query()
                .Where(e => e.PostingDate >= from && e.PostingDate <= to && linked.Contains(e.CostCenterId))
                .Select(e => new LedgerAmount(e.CostCenterId, e.NatureType, e.Amount)),
            cancellationToken).ConfigureAwait(false);
        var moved = await transfers.ListAsync(t => t.TransferDate >= from && t.TransferDate <= to, cancellationToken).ConfigureAwait(false);
        return new ResponsibilityBook(all, CenterTree.Nodes(all), postings, moved);
    }
}
