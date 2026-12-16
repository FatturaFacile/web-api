// <copyright file="ListExclusionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DebtCollection.Exclusions;

/// <summary>Handles <see cref="ListExclusionsQuery"/>.</summary>
/// <param name="exclusions">The exclusions.</param>
/// <param name="executor">The query executor.</param>
/// <param name="reader">The exclusion reader.</param>
public sealed class ListExclusionsQueryHandler(IRepository<DunningExclusion> exclusions, IQueryExecutor executor, ExclusionReader reader)
    : IRequestHandler<ListExclusionsQuery, IReadOnlyList<ExclusionDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ExclusionDto>> Handle(ListExclusionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ExclusionDto>> HandleCoreAsync(ListExclusionsQuery request, CancellationToken cancellationToken)
    {
        var query = exclusions.Query();
        if (DebtFilterRules.Id(request.Filters.CustomerId.Value) is { } customer)
        {
            query = query.Where(e => e.CustomerId == customer);
        }

        if (DebtFilterRules.IsTrue(request.Filters.Active.Value))
        {
            query = query.Where(e => e.ReleasedAt == null);
        }

        var rows = await executor.ToListAsync(query.OrderByDescending(e => e.CreatedAt), cancellationToken).ConfigureAwait(false);
        return await reader.PresentAsync(rows, cancellationToken).ConfigureAwait(false);
    }
}
