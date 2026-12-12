// <copyright file="SlottingRuleLookups.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;

namespace FatturaFacile.Application.Wms.SlottingRules;

/// <summary>
/// The checks of the slotting rule form that need the database: the warehouse and the target zone of the company.
/// </summary>
/// <param name="warehouses">The warehouses.</param>
/// <param name="zones">The warehouse zones.</param>
public sealed class SlottingRuleLookups(IRepository<Warehouse> warehouses, IRepository<WarehouseZone> zones)
{
    /// <summary>Checks the warehouse and the target zone of a rule.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="warehouseId">The warehouse (creation only).</param>
    /// <param name="targetZoneId">The target zone.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the checks are done.</returns>
    public Task CheckAsync(ICollection<ValidationFailure> failures, Optional<Guid?> warehouseId, Optional<Guid?> targetZoneId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        return CheckCoreAsync(failures, warehouseId, targetZoneId, cancellationToken);
    }

    private async Task CheckCoreAsync(ICollection<ValidationFailure> failures, Optional<Guid?> warehouseId, Optional<Guid?> targetZoneId, CancellationToken cancellationToken)
    {
        if (warehouseId.Value is { } warehouse && !await warehouses.AnyAsync(w => w.Id == warehouse, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "warehouse_id", "The selected warehouse id is invalid.");
        }

        if (targetZoneId.Value is { } zone && !await zones.AnyAsync(z => z.Id == zone, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "target_zone_id", "The selected target zone id is invalid.");
        }
    }
}
