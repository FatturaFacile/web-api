// <copyright file="ListRelatedCentersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AnalyticalAccounting.Centers;

/// <summary>Handles <see cref="ListRelatedCentersQuery"/>.</summary>
/// <param name="centers">The centers.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListRelatedCentersQueryHandler(IRepository<AnalyticalCenter> centers, IMapper mapper)
    : IRequestHandler<ListRelatedCentersQuery, IReadOnlyList<CenterRowDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CenterRowDto>> Handle(ListRelatedCentersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CenterRowDto>> HandleCoreAsync(ListRelatedCentersQuery request, CancellationToken cancellationToken)
    {
        var all = await centers.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        if (all.All(c => c.Id != request.Id))
        {
            throw AnalyticalErrors.CenterNotFound();
        }

        var tree = CenterTree.Map(all);
        HashSet<Guid> related = request.Descendants
            ? [.. CenterHierarchy.DescendantIds(tree, request.Id)]
            : [.. CenterHierarchy.AncestorIds(tree, request.Id).Skip(1)];
        return [.. CenterTree.Ordered(all.Where(c => related.Contains(c.Id)), activeOnly: false).Select(mapper.Map<CenterRowDto>)];
    }
}
