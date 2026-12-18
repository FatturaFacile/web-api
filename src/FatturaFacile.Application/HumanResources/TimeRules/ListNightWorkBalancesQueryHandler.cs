// <copyright file="ListNightWorkBalancesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>
/// Handles <see cref="ListNightWorkBalancesQuery"/>. For one user the balance is evaluated again from the recorded working time
/// and stored, so the call writes the balance row; the user reaches the own balance, the managers anybody's. Without a user the
/// stored balances of the company are listed, for the managers.
/// </summary>
/// <param name="actors">The actors.</param>
/// <param name="compensation">The night work compensation.</param>
/// <param name="balances">The balances.</param>
/// <param name="executor">The query executor.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="clock">The clock.</param>
public sealed class ListNightWorkBalancesQueryHandler(
    TimeActors actors,
    NightWorkCompensation compensation,
    IRepository<NightCompensationBalance> balances,
    IQueryExecutor executor,
    IMapper mapper,
    TimeProvider clock) : IRequestHandler<ListNightWorkBalancesQuery, IReadOnlyList<NightWorkBalanceDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<NightWorkBalanceDto>> Handle(ListNightWorkBalancesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<NightWorkBalanceDto>> HandleCoreAsync(ListNightWorkBalancesQuery request, CancellationToken cancellationToken)
    {
        var year = request.Year ?? TimeClock.ToLocal(clock.GetUtcNow().UtcDateTime).Year;
        if (request.UserId is { } userId)
        {
            await actors.EnsureCanReachAsync(userId, cancellationToken).ConfigureAwait(false);
            await actors.EnsureMemberAsync(userId, cancellationToken).ConfigureAwait(false);
            _ = await compensation.EvaluateYearToDateAsync(userId, year, upTo: null, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            await actors.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        }

        var query = balances.Query().Where(x => x.Year == year);
        if (request.UserId is { } only)
        {
            query = query.Where(x => x.UserId == only);
        }

        var rows = await executor.ToListAsync(query.OrderByDescending(x => x.YtdNightShifts).ThenBy(x => x.Id), cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(mapper.Map<NightWorkBalanceDto>)];
    }
}
