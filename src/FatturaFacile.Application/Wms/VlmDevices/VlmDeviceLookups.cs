// <copyright file="VlmDeviceLookups.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using FluentValidation.Results;

namespace FatturaFacile.Application.Wms.VlmDevices;

/// <summary>
/// The checks of the lift form that need the database: the warehouse and the zone of the company, the zone being one of the
/// warehouse of the lift, and the code, unique in the warehouse.
/// </summary>
/// <param name="devices">The lifts.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="zones">The warehouse zones.</param>
public sealed class VlmDeviceLookups(IRepository<VlmDevice> devices, IRepository<Warehouse> warehouses, IRepository<WarehouseZone> zones)
{
    /// <summary>Checks the references and the code of a new lift.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="command">The registration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the checks are done.</returns>
    public Task CheckCreateAsync(ICollection<ValidationFailure> failures, CreateVlmDeviceCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(command);
        return CheckCreateCoreAsync(failures, command, cancellationToken);
    }

    /// <summary>Checks the references and the code of a changed lift.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="command">The change.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the checks are done.</returns>
    public Task CheckUpdateAsync(ICollection<ValidationFailure> failures, UpdateVlmDeviceCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(command);
        return CheckUpdateCoreAsync(failures, command, cancellationToken);
    }

    private async Task CheckCreateCoreAsync(ICollection<ValidationFailure> failures, CreateVlmDeviceCommand command, CancellationToken cancellationToken)
    {
        var warehouse = command.WarehouseId.Value;
        if (warehouse is { } id && !await warehouses.AnyAsync(w => w.Id == id, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "warehouse_id", "The selected warehouse id is invalid.");
            warehouse = null;
        }

        await CheckZoneAsync(failures, command.WarehouseZoneId, warehouse, cancellationToken).ConfigureAwait(false);
        if (warehouse is { } known)
        {
            await CheckCodeAsync(failures, known, command.Code, ignored: null, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task CheckUpdateCoreAsync(ICollection<ValidationFailure> failures, UpdateVlmDeviceCommand command, CancellationToken cancellationToken)
    {
        var device = await devices.GetByIdAsync(command.DeviceId, cancellationToken).ConfigureAwait(false);
        if (device is null)
        {
            return;
        }

        await CheckZoneAsync(failures, command.WarehouseZoneId, device.WarehouseId, cancellationToken).ConfigureAwait(false);
        await CheckCodeAsync(failures, device.WarehouseId, command.Code, device.Id, cancellationToken).ConfigureAwait(false);
    }

    private async Task CheckZoneAsync(ICollection<ValidationFailure> failures, Optional<Guid?> zone, Guid? warehouse, CancellationToken cancellationToken)
    {
        if (zone.Value is not { } zoneId)
        {
            return;
        }

        var row = (await zones.ListAsync(z => z.Id == zoneId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (row is null)
        {
            ContractRules.Add(failures, "warehouse_zone_id", "The selected warehouse zone id is invalid.");
        }
        else if (warehouse is null || row.WarehouseId != warehouse)
        {
            ContractRules.Add(failures, "warehouse_zone_id", "The zone does not belong to the warehouse of the lift.");
        }
    }

    private async Task CheckCodeAsync(ICollection<ValidationFailure> failures, Guid warehouse, Optional<string?> code, Guid? ignored, CancellationToken cancellationToken)
    {
        if (code.Value is { Length: > 0 and <= VlmDevice.CodeMaxLength } text
            && await devices.AnyAsync(d => d.WarehouseId == warehouse && d.Code == text && d.Id != ignored, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "code", "The code has already been taken.");
        }
    }
}
