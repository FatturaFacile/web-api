// <copyright file="CommitScanCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Scanning.Sync;
using MediatR;

namespace FatturaFacile.Application.Wms.Scanning;

/// <summary>
/// Handles <see cref="CommitScanCommand"/>.
/// </summary>
/// <param name="engine">The engine.</param>
public sealed class CommitScanCommandHandler(ScanSyncEngine engine) : IRequestHandler<CommitScanCommand, ScanSubmitResultDto>
{
    /// <inheritdoc />
    public Task<ScanSubmitResultDto> Handle(CommitScanCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return engine.SubmitAsync(request.Event, offline: false, cancellationToken);
    }
}
