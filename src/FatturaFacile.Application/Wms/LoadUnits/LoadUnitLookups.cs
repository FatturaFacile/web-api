// <copyright file="LoadUnitLookups.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using FluentValidation.Results;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// The checks of the load unit form that need the database: the warehouse and the bin of the company and the unique license plate number.
/// </summary>
/// <param name="warehouses">The warehouses.</param>
/// <param name="bins">The bins.</param>
/// <param name="units">The load units.</param>
public sealed class LoadUnitLookups(IRepository<Warehouse> warehouses, IRepository<WarehouseBin> bins, IRepository<LoadUnit> units)
{
    /// <summary>Checks the warehouse, the bin and the license plate number of a new unit.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="command">The form.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the checks are done.</returns>
    public Task CheckAsync(ICollection<ValidationFailure> failures, CreateLoadUnitCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(command);
        return CheckCoreAsync(failures, command, cancellationToken);
    }

    private async Task CheckCoreAsync(ICollection<ValidationFailure> failures, CreateLoadUnitCommand command, CancellationToken cancellationToken)
    {
        if (command.WarehouseId.Value is { } warehouse && !await warehouses.AnyAsync(w => w.Id == warehouse, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "warehouse_id", "The selected warehouse id is invalid.");
        }

        if (command.BinId.Value is { } bin && !await bins.AnyAsync(b => b.Id == bin, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "bin_id", "The selected bin id is invalid.");
        }

        if (command.Lpn.Value is { Length: > 0 } lpn && await units.AnyAsync(u => u.Lpn == lpn, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "lpn", "The lpn has already been taken.");
        }
    }
}
