// <copyright file="GetCenterTreeQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AnalyticalAccounting.Centers;

/// <summary>Handles <see cref="GetCenterTreeQuery"/>.</summary>
/// <param name="centers">The centers.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetCenterTreeQueryHandler(IRepository<AnalyticalCenter> centers, IMapper mapper)
    : IRequestHandler<GetCenterTreeQuery, IReadOnlyList<CenterTreeNodeDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CenterTreeNodeDto>> Handle(GetCenterTreeQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CenterTreeNodeDto>> HandleCoreAsync(GetCenterTreeQuery request, CancellationToken cancellationToken)
    {
        if (request.RootId is not null && !Guid.TryParse(request.RootId, out _))
        {
            return [];
        }

        var all = await centers.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        Guid? root = request.RootId is null ? null : Guid.Parse(request.RootId);
        return CenterTree.Nested(CenterTree.Ordered(all, request.ActiveOnly), root, mapper);
    }
}
