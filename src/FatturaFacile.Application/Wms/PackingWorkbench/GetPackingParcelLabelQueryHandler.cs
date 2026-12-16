// <copyright file="GetPackingParcelLabelQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>Handles <see cref="GetPackingParcelLabelQuery"/>.</summary>
/// <param name="guard">The loader of parcels.</param>
/// <param name="labels">The labels.</param>
public sealed class GetPackingParcelLabelQueryHandler(PackingGuard guard, PackingLabelService labels) : IRequestHandler<GetPackingParcelLabelQuery, PackingLabelFile>
{
    /// <inheritdoc />
    public Task<PackingLabelFile> Handle(GetPackingParcelLabelQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PackingLabelFile> HandleCoreAsync(GetPackingParcelLabelQuery query, CancellationToken cancellationToken)
    {
        var parcel = await guard.ParcelAsync(query.ParcelId, cancellationToken).ConfigureAwait(false);
        return await labels.FileAsync(parcel, query.Format ?? "zpl", cancellationToken).ConfigureAwait(false);
    }
}
