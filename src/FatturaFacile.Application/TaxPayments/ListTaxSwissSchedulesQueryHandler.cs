// <copyright file="ListTaxSwissSchedulesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxPayments;
using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Handles <see cref="ListTaxSwissSchedulesQuery"/>.</summary>
/// <param name="schedules">The plans.</param>
/// <param name="installments">The installments.</param>
/// <param name="store">The presentation.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListTaxSwissSchedulesQueryHandler(
    IRepository<TaxSwissSchedule> schedules,
    IRepository<TaxSwissInstallment> installments,
    TaxSwissSchedules store,
    IGridQuery gridQuery)
    : IRequestHandler<ListTaxSwissSchedulesQuery, GridResult<TaxSwissScheduleDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<TaxSwissScheduleDto>> Handle(ListTaxSwissSchedulesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<TaxSwissScheduleDto>> HandleCoreAsync(ListTaxSwissSchedulesQuery request, CancellationToken cancellationToken)
    {
        var query = schedules.Query();
        if (request.TaxYear is { } year)
        {
            query = query.Where(s => s.TaxYear == year);
        }

        if (!string.IsNullOrEmpty(request.AuthorityLevel))
        {
            var level = request.AuthorityLevel;
            query = query.Where(s => s.AuthorityLevel == level);
        }

        if (!string.IsNullOrEmpty(request.CantonCode))
        {
            var canton = request.CantonCode.ToUpperInvariant();
            query = query.Where(s => s.CantonCode == canton);
        }

        var ordered = query.OrderByDescending(s => s.TaxYear).ThenBy(s => s.AuthorityLevel).ThenBy(s => s.Id);
        var result = await gridQuery.ExecuteAsync(ordered, TaxPaymentListings.SwissSchedules, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var ids = result.Page?.Items.Select(s => s.Id).ToList() ?? [];
        var rows = await installments.ListAsync(i => ids.Contains(i.ScheduleId), cancellationToken).ConfigureAwait(false);
        var bySchedule = rows.ToLookup(i => i.ScheduleId);
        return result.Map(s => store.Present(s, bySchedule[s.Id]));
    }
}
