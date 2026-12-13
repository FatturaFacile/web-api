// <copyright file="GetManifestQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Manifests;

/// <summary>
/// Handles <see cref="GetManifestQuery"/>.
/// </summary>
/// <param name="manifests">The manifests.</param>
/// <param name="reader">The reader.</param>
public sealed class GetManifestQueryHandler(IRepository<WmsCarrierManifest> manifests, ManifestReader reader)
    : IRequestHandler<GetManifestQuery, ManifestDto>
{
    /// <inheritdoc />
    public Task<ManifestDto> Handle(GetManifestQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ManifestDto> HandleCoreAsync(GetManifestQuery request, CancellationToken cancellationToken)
    {
        var manifest = await manifests.GetByIdAsync(request.ManifestId, cancellationToken).ConfigureAwait(false) ?? throw ManifestErrors.NotFound();
        return await reader.PresentDetailAsync(manifest, cancellationToken).ConfigureAwait(false);
    }
}
