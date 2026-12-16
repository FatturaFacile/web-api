// <copyright file="GetFinancialKpisQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Controlling.Kpis;

/// <summary>Handles <see cref="GetFinancialKpisQuery"/>.</summary>
/// <param name="snapshots">The snapshots.</param>
/// <param name="executor">The query executor.</param>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class GetFinancialKpisQueryHandler(IRepository<FinancialSnapshot> snapshots, IQueryExecutor executor, ITenantCalendar calendar)
    : IRequestHandler<GetFinancialKpisQuery, FinancialKpisDto>
{
    /// <inheritdoc/>
    public Task<FinancialKpisDto> Handle(GetFinancialKpisQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FinancialKpisDto> HandleCoreAsync(GetFinancialKpisQuery request, CancellationToken cancellationToken)
    {
        var asOf = string.IsNullOrWhiteSpace(request.AsOf)
            ? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false)
            : DateOnly.ParseExact(request.AsOf, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        var months = string.IsNullOrWhiteSpace(request.Months) ? 12 : int.Parse(request.Months, CultureInfo.InvariantCulture);
        var latest = await executor.ToListAsync(
            snapshots.Query().Where(s => s.SnapshotDate <= asOf).OrderByDescending(s => s.SnapshotDate).Take(months + 1),
            cancellationToken).ConfigureAwait(false);
        return FinancialKpiCalculator.Compute([.. latest.OrderBy(s => s.SnapshotDate)], months);
    }
}
