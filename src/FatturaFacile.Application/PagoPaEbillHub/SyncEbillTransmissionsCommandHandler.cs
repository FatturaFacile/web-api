// <copyright file="SyncEbillTransmissionsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>Handles <see cref="SyncEbillTransmissionsCommand"/>.</summary>
/// <param name="synchronizer">The synchronizer.</param>
public sealed class SyncEbillTransmissionsCommandHandler(EbillHubSynchronizer synchronizer)
    : IRequestHandler<SyncEbillTransmissionsCommand, EbillHubSyncDto>
{
    /// <inheritdoc/>
    public Task<EbillHubSyncDto> Handle(SyncEbillTransmissionsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return synchronizer.SyncAsync(cancellationToken);
    }
}
