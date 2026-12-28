// <copyright file="GetResponsibilityCenterTreeQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResponsibilityCenters;
using MediatR;

namespace FatturaFacile.Application.ResponsibilityCenters;

/// <summary>Handles <see cref="GetResponsibilityCenterTreeQuery"/>.</summary>
/// <param name="centers">The centers.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetResponsibilityCenterTreeQueryHandler(IRepository<ResponsibilityCenter> centers, IMapper mapper)
    : IRequestHandler<GetResponsibilityCenterTreeQuery, IReadOnlyList<ResponsibilityCenterNodeDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ResponsibilityCenterNodeDto>> Handle(GetResponsibilityCenterTreeQuery request, CancellationToken cancellationToken) =>
        HandleCoreAsync(cancellationToken);

    private async Task<IReadOnlyList<ResponsibilityCenterNodeDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var all = await centers.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var ids = all.Select(c => c.Id).ToHashSet();
        var children = all.OrderBy(c => c.Code, StringComparer.Ordinal)
            .ToLookup(c => c.ParentId is { } parent && ids.Contains(parent) ? parent : Guid.Empty);

        IReadOnlyList<ResponsibilityCenterNodeDto> Level(Guid parent) =>
            [.. children[parent].Select(c => mapper.Map<ResponsibilityCenterNodeDto>(c) with { Children = Level(c.Id) })];

        return Level(Guid.Empty);
    }
}
