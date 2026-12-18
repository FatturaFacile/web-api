// <copyright file="RecalculateRpSnapshotsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Handles <see cref="RecalculateRpSnapshotsCommand"/>.</summary>
/// <param name="snapshots">The snapshot service.</param>
public sealed class RecalculateRpSnapshotsCommandHandler(RpSnapshotService snapshots) : IRequestHandler<RecalculateRpSnapshotsCommand, RpRecalculationDto>
{
    /// <inheritdoc/>
    public Task<RpRecalculationDto> Handle(RecalculateRpSnapshotsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var employee = request.EmployeeId.Or(fallback: null);
        return snapshots.SyncAsync(employee is { } id ? [id] : null, request.From.Or(fallback: null)!.Value, request.To.Or(fallback: null)!.Value, cancellationToken);
    }
}
