// <copyright file="GetConsolidationGoodwillScheduleQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Handles <see cref="GetConsolidationGoodwillScheduleQuery"/>: the goodwill of the acquisitions of the group up to the period of the
/// run, by the goodwill policies the group has now.
/// </summary>
/// <param name="store">The run store.</param>
/// <param name="groups">The group store.</param>
/// <param name="loader">The inputs loader.</param>
public sealed class GetConsolidationGoodwillScheduleQueryHandler(ConsolidationRunStore store, ConsolidationGroupStore groups, ConsolidationInputsLoader loader)
    : IRequestHandler<GetConsolidationGoodwillScheduleQuery, GoodwillScheduleDto>
{
    /// <inheritdoc/>
    public Task<GoodwillScheduleDto> Handle(GetConsolidationGoodwillScheduleQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GoodwillScheduleDto> HandleCoreAsync(GetConsolidationGoodwillScheduleQuery query, CancellationToken cancellationToken)
    {
        var run = await store.GetAsync(query.RunId, cancellationToken).ConfigureAwait(false);
        var group = await groups.GetAsync(run.GroupId, cancellationToken).ConfigureAwait(false);
        var acquisitions = await loader.AcquisitionsAsync(group, run.PeriodEnd, cancellationToken).ConfigureAwait(false);
        return GoodwillScheduleDto.Build(run, group, acquisitions);
    }
}
