// <copyright file="DeletePackingParcelCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>Handles <see cref="DeletePackingParcelCommand"/>.</summary>
/// <param name="guard">The loader of parcels.</param>
/// <param name="parcelService">The parcels.</param>
public sealed class DeletePackingParcelCommandHandler(PackingGuard guard, PackingParcelService parcelService) : IRequestHandler<DeletePackingParcelCommand, Unit>
{
    /// <inheritdoc />
    public Task<Unit> Handle(DeletePackingParcelCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeletePackingParcelCommand command, CancellationToken cancellationToken)
    {
        var (parcel, _) = await guard.OpenParcelAsync(command.ParcelId, cancellationToken).ConfigureAwait(false);
        await parcelService.DeleteAsync(parcel, cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
