// <copyright file="GetPackingSessionQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>Handles <see cref="GetPackingSessionQuery"/>.</summary>
/// <param name="guard">The loader of sessions.</param>
/// <param name="snapshots">The presenter of sessions.</param>
public sealed class GetPackingSessionQueryHandler(PackingGuard guard, PackingSnapshotBuilder snapshots) : IRequestHandler<GetPackingSessionQuery, PackingSessionDto>
{
    /// <inheritdoc />
    public Task<PackingSessionDto> Handle(GetPackingSessionQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PackingSessionDto> HandleCoreAsync(GetPackingSessionQuery query, CancellationToken cancellationToken)
    {
        var session = await guard.SessionAsync(query.SessionId, cancellationToken).ConfigureAwait(false);
        return await snapshots.DetailAsync(session, resolvedVia: null, cancellationToken).ConfigureAwait(false);
    }
}
