// <copyright file="ClosePackingSessionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>Handles <see cref="ClosePackingSessionCommand"/>.</summary>
/// <param name="guard">The loader of sessions.</param>
/// <param name="closer">The order closure.</param>
public sealed class ClosePackingSessionCommandHandler(PackingGuard guard, PackingOrderCloser closer)
    : IRequestHandler<ClosePackingSessionCommand, PackingCloseResultDto>
{
    /// <inheritdoc />
    public Task<PackingCloseResultDto> Handle(ClosePackingSessionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PackingCloseResultDto> HandleCoreAsync(ClosePackingSessionCommand command, CancellationToken cancellationToken)
    {
        var session = await guard.OpenSessionAsync(command.SessionId, cancellationToken).ConfigureAwait(false);
        return await closer.CloseAsync(session, command.LabelFormat.Value, cancellationToken).ConfigureAwait(false);
    }
}
