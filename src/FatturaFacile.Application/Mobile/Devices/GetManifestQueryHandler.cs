// <copyright file="GetManifestQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Mobile;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Mobile.Devices;

/// <summary>
/// Handles <see cref="GetManifestQuery"/>.
/// </summary>
/// <param name="resolver">The resolver of the current device.</param>
/// <param name="manifests">The manifests.</param>
public sealed class GetManifestQueryHandler(CurrentDeviceResolver resolver, IRepository<MobileOfflineCacheManifest> manifests)
    : IRequestHandler<GetManifestQuery, IReadOnlyList<ManifestEntryDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ManifestEntryDto>> Handle(GetManifestQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<ManifestEntryDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var device = await resolver.FindAsync(cancellationToken).ConfigureAwait(false);
        if (device is null)
        {
            return [];
        }

        var rows = await manifests.ListAsync(m => m.MobileDeviceSessionId == device.Id, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(m => m.EntityName, StringComparer.Ordinal).Select(ManifestEntryDto.From)];
    }
}
