// <copyright file="UpdateManifestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Mobile;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Mobile.Devices;

/// <summary>
/// Handles <see cref="UpdateManifestCommand"/>: one manifest per entity and device, created or updated; a request that does not
/// come from a registered device is a 428.
/// </summary>
/// <param name="resolver">The resolver of the current device.</param>
/// <param name="manifests">The manifests.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateManifestCommandHandler(CurrentDeviceResolver resolver, IRepository<MobileOfflineCacheManifest> manifests, IDateTimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateManifestCommand, IReadOnlyList<ManifestEntryDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ManifestEntryDto>> Handle(UpdateManifestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ManifestEntryDto>> HandleCoreAsync(UpdateManifestCommand request, CancellationToken cancellationToken)
    {
        var device = await resolver.RequireAsync("Register the device first (POST /mobile/devices).", cancellationToken).ConfigureAwait(false);
        var rows = (await manifests.ListAsync(m => m.MobileDeviceSessionId == device.Id, cancellationToken).ConfigureAwait(false))
            .ToDictionary(m => m.EntityName, StringComparer.Ordinal);
        foreach (var entry in request.Entities!)
        {
            if (rows.TryGetValue(entry.EntityName!, out var row))
            {
                Apply(row, entry);
                manifests.Update(row);
                continue;
            }

            row = new MobileOfflineCacheManifest { MobileDeviceSessionId = device.Id, EntityName = entry.EntityName! };
            row.AssignTenant(device.TenantId);
            Apply(row, entry);
            await manifests.AddAsync(row, cancellationToken).ConfigureAwait(false);
            rows[row.EntityName] = row;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return [.. rows.Values.OrderBy(m => m.EntityName, StringComparer.Ordinal).Select(ManifestEntryDto.From)];
    }

    private void Apply(MobileOfflineCacheManifest row, ManifestEntryInput entry)
    {
        row.LastSyncedAt = entry.LastSyncedAt ?? clock.UtcNow;
        row.RecordCount = entry.RecordCount!.Value;
        row.StorageBytes = entry.StorageBytes!.Value;
    }
}
