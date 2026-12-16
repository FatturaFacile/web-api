// <copyright file="ListFlatCentersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AnalyticalAccounting.Centers;

/// <summary>Handles <see cref="ListFlatCentersQuery"/>.</summary>
/// <param name="centers">The centers.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListFlatCentersQueryHandler(IRepository<AnalyticalCenter> centers, IMapper mapper)
    : IRequestHandler<ListFlatCentersQuery, IReadOnlyList<CenterRowDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CenterRowDto>> Handle(ListFlatCentersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CenterRowDto>> HandleCoreAsync(ListFlatCentersQuery request, CancellationToken cancellationToken)
    {
        var all = await centers.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return [.. CenterTree.DepthFirst(CenterTree.Ordered(all, request.ActiveOnly)).Select(mapper.Map<CenterRowDto>)];
    }
}
