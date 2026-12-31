// <copyright file="GetSnapshotQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Handles <see cref="GetSnapshotQuery"/>.</summary>
/// <param name="snapshots">The snapshots.</param>
/// <param name="resources">The sources.</param>
/// <param name="access">The access rules.</param>
/// <param name="guard">The guard of the figures.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetSnapshotQueryHandler(
    IRepository<BiSnapshot> snapshots,
    BiResources resources,
    BiAccess access,
    SnapshotGuard guard,
    IMapper mapper)
    : IRequestHandler<GetSnapshotQuery, SnapshotDto>
{
    /// <inheritdoc/>
    public Task<SnapshotDto> Handle(GetSnapshotQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SnapshotDto> HandleCoreAsync(GetSnapshotQuery request, CancellationToken cancellationToken)
    {
        var snapshot = await snapshots.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BiErrors.SnapshotNotFound();
        var resource = await resources.GetAsync(snapshot.SourceType, snapshot.SourceId, cancellationToken).ConfigureAwait(false);
        _ = await access.RequireViewAsync(resource, snapshot.SourceType, cancellationToken).ConfigureAwait(false);
        var payload = await guard.ReadAsync(snapshot, cancellationToken).ConfigureAwait(false);
        return mapper.Map<SnapshotDto>(snapshot) with { Payload = payload };
    }
}
