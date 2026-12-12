// <copyright file="WaveRuleLookups.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;

namespace FatturaFacile.Application.Wms.WaveRules;

/// <summary>
/// The check of the wave rule form that needs the database: the warehouse of the company.
/// </summary>
/// <param name="warehouses">The warehouses.</param>
public sealed class WaveRuleLookups(IRepository<Warehouse> warehouses)
{
    /// <summary>Checks the warehouse of a new rule.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the check is done.</returns>
    public Task CheckWarehouseAsync(ICollection<ValidationFailure> failures, Optional<Guid?> warehouseId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        return CheckWarehouseCoreAsync(failures, warehouseId, cancellationToken);
    }

    private async Task CheckWarehouseCoreAsync(ICollection<ValidationFailure> failures, Optional<Guid?> warehouseId, CancellationToken cancellationToken)
    {
        if (warehouseId.Value is { } warehouse && !await warehouses.AnyAsync(w => w.Id == warehouse, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "warehouse_id", "The selected warehouse id is invalid.");
        }
    }
}
