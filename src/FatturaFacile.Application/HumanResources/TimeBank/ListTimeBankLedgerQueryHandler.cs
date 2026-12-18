// <copyright file="ListTimeBankLedgerQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeBank;

/// <summary>Handles <see cref="ListTimeBankLedgerQuery"/>: everybody reads their own ledger, the managers anybody's.</summary>
/// <param name="actors">The actors.</param>
/// <param name="entries">The ledger.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListTimeBankLedgerQueryHandler(TimeActors actors, IRepository<TimeBankEntry> entries, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListTimeBankLedgerQuery, GridResult<TimeBankEntryDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<TimeBankEntryDto>> Handle(ListTimeBankLedgerQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<TimeBankEntryDto>> HandleCoreAsync(ListTimeBankLedgerQuery request, CancellationToken cancellationToken)
    {
        var employeeId = request.EmployeeId ?? actors.RequireUserId();
        await actors.EnsureCanReachAsync(employeeId, cancellationToken).ConfigureAwait(false);
        await actors.EnsureMemberAsync(employeeId, cancellationToken).ConfigureAwait(false);
        var query = entries.Query().Where(x => x.UserId == employeeId);
        if (request.From is { } from)
        {
            query = query.Where(x => x.EffectiveDate >= from);
        }

        if (request.To is { } to)
        {
            query = query.Where(x => x.EffectiveDate <= to);
        }

        var ordered = query.OrderByDescending(x => x.EffectiveDate).ThenByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id);
        var result = await gridQuery.ExecuteAsync(ordered, TimeBankListing.Entries, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<TimeBankEntryDto>);
    }
}
