// <copyright file="ScannerDeviceLookups.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using FluentValidation.Results;

namespace FatturaFacile.Application.Wms.ScannerDevices;

/// <summary>
/// The checks of a scanning device that read the database: the warehouse, the zone and the profile it points to.
/// </summary>
/// <param name="warehouses">The warehouses.</param>
/// <param name="zones">The warehouse zones.</param>
/// <param name="profiles">The scanner profiles.</param>
public sealed class ScannerDeviceLookups(IRepository<Warehouse> warehouses, IRepository<WarehouseZone> zones, IRepository<ScannerProfile> profiles)
{
    /// <summary>
    /// Checks that the records a device points to exist in the company.
    /// </summary>
    /// <param name="failures">Where the failures are added.</param>
    /// <param name="body">The fields.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the checks are done.</returns>
    public Task CheckReferencesAsync(ICollection<ValidationFailure> failures, IScannerDeviceBody body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        return CheckReferencesCoreAsync(failures, body, cancellationToken);
    }

    private async Task CheckReferencesCoreAsync(ICollection<ValidationFailure> failures, IScannerDeviceBody body, CancellationToken cancellationToken)
    {
        if (body.WarehouseId.Value is { } warehouse && !await warehouses.AnyAsync(w => w.Id == warehouse, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "warehouse_id", "The selected warehouse id is invalid.");
        }

        if (body.WarehouseZoneId.Value is { } zone && !await zones.AnyAsync(z => z.Id == zone, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "warehouse_zone_id", "The selected warehouse zone id is invalid.");
        }

        if (body.ProfileId.Value is { } profile && !await profiles.AnyAsync(p => p.Id == profile, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "profile_id", "The selected profile id is invalid.");
        }
    }
}
