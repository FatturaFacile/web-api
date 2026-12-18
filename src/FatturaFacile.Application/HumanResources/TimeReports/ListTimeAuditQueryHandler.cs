// <copyright file="ListTimeAuditQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>
/// Handles <see cref="ListTimeAuditQuery"/>: everyone reads the own history, the owners and administrators of the company
/// read the history of any user and of the whole company.
/// </summary>
/// <param name="actors">The actors.</param>
/// <param name="history">The history.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListTimeAuditQueryHandler(TimeActors actors, IRepository<TimeAuditRecord> history, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListTimeAuditQuery, GridResult<TimeAuditEntryDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<TimeAuditEntryDto>> Handle(ListTimeAuditQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<TimeAuditEntryDto>> HandleCoreAsync(ListTimeAuditQuery request, CancellationToken cancellationToken)
    {
        var actor = actors.RequireUserId();
        var employeeId = request.EmployeeId;
        if (employeeId is null && !await actors.IsManagerAsync(cancellationToken).ConfigureAwait(false))
        {
            employeeId = actor;
        }

        if (employeeId is null || employeeId != actor)
        {
            await actors.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        }

        var query = history.Query();
        if (employeeId is { } user)
        {
            query = query.Where(x => x.UserId == user);
        }

        if (request.From is { } from)
        {
            var start = TimeClock.StartOfDayUtc(from);
            query = query.Where(x => x.OccurredAt >= start);
        }

        if (request.To is { } to)
        {
            var end = TimeClock.StartOfDayUtc(to.AddDays(1));
            query = query.Where(x => x.OccurredAt < end);
        }

        var ordered = query.OrderByDescending(x => x.OccurredAt).ThenByDescending(x => x.Id);
        var result = await gridQuery.ExecuteAsync(ordered, TimeReportListing.Audit, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<TimeAuditEntryDto>);
    }
}
