// <copyright file="PackingStationLookups.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using FluentValidation.Results;

namespace FatturaFacile.Application.Wms.PackingStations;

/// <summary>
/// The checks of a packing station that read the database: the warehouse and the unique code.
/// </summary>
/// <param name="stations">The stations.</param>
/// <param name="warehouses">The warehouses.</param>
public sealed class PackingStationLookups(IRepository<PackingStation> stations, IRepository<Warehouse> warehouses)
{
    /// <summary>
    /// Checks the warehouse and the code of a station to create.
    /// </summary>
    /// <param name="failures">Where the failures are added.</param>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="code">The code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the checks are done.</returns>
    public Task CheckCreateAsync(ICollection<ValidationFailure> failures, Optional<Guid?> warehouseId, Optional<string?> code, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        return CheckCreateCoreAsync(failures, warehouseId, code, cancellationToken);
    }

    /// <summary>
    /// Checks the code of a station to change.
    /// </summary>
    /// <param name="failures">Where the failures are added.</param>
    /// <param name="code">The code.</param>
    /// <param name="stationId">The station being changed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the check is done.</returns>
    public Task CheckCodeAsync(ICollection<ValidationFailure> failures, Optional<string?> code, Guid? stationId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        return CheckCodeCoreAsync(failures, code, stationId, cancellationToken);
    }

    private async Task CheckCreateCoreAsync(ICollection<ValidationFailure> failures, Optional<Guid?> warehouseId, Optional<string?> code, CancellationToken cancellationToken)
    {
        if (warehouseId.Value is not { } warehouse)
        {
            return;
        }

        if (!await warehouses.AnyAsync(w => w.Id == warehouse, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "warehouse_id", "The selected warehouse id is invalid.");
            return;
        }

        await CheckCodeCoreAsync(failures, code, ignored: null, cancellationToken).ConfigureAwait(false);
    }

    private async Task CheckCodeCoreAsync(ICollection<ValidationFailure> failures, Optional<string?> code, Guid? ignored, CancellationToken cancellationToken)
    {
        if (code.Value is { Length: > 0 and <= PackingStation.CodeMaxLength } text
            && await stations.AnyAsync(s => s.Code == text && s.Id != ignored, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "code", "The code has already been taken.");
        }
    }
}
