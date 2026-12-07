// <copyright file="ListIntragroupDividendsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Handles <see cref="ListIntragroupDividendsQuery"/>: the dividends of the group, the latest date first.
/// </summary>
/// <param name="groups">The group store.</param>
/// <param name="dividends">The dividend repository.</param>
public sealed class ListIntragroupDividendsQueryHandler(ConsolidationGroupStore groups, IRepository<IntragroupDividend> dividends)
    : IRequestHandler<ListIntragroupDividendsQuery, IReadOnlyList<IntragroupDividendDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<IntragroupDividendDto>> Handle(ListIntragroupDividendsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<IntragroupDividendDto>> HandleCoreAsync(ListIntragroupDividendsQuery query, CancellationToken cancellationToken)
    {
        var group = await groups.GetAsync(query.GroupId, cancellationToken).ConfigureAwait(false);
        var rows = await dividends.ListAsync(d => d.GroupId == group.Id, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderByDescending(d => d.DividendDate).ThenBy(d => d.Id).Select(IntragroupDividendDto.From)];
    }
}
