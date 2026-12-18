// <copyright file="ListRpResourcesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using MediatR;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Handles <see cref="ListRpResourcesQuery"/>.</summary>
/// <param name="directory">The directory.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="clock">The clock.</param>
public sealed class ListRpResourcesQueryHandler(
    RpResourceDirectory directory,
    IMapper mapper,
    TimeProvider clock) : IRequestHandler<ListRpResourcesQuery, IReadOnlyList<RpResourceDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<RpResourceDto>> Handle(ListRpResourcesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<RpResourceDto>> HandleCoreAsync(ListRpResourcesQuery request, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
        var resources = await directory.ResourcesAsync(RpFilters.Id(request.DepartmentId), today, cancellationToken).ConfigureAwait(false);
        return [.. resources.Select(mapper.Map<RpResourceDto>)];
    }
}
