// <copyright file="ReleasePickWaveCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Waves;

/// <summary>
/// Validates <see cref="ReleasePickWaveCommand"/> (the legacy "ReleasePickWaveRequest").
/// </summary>
public sealed class ReleasePickWaveCommandValidator : AbstractValidator<ReleasePickWaveCommand>
{
    private const int MaxOrders = 200;

    /// <summary>
    /// Initializes a new instance of the <see cref="ReleasePickWaveCommandValidator"/> class.
    /// </summary>
    /// <param name="warehouses">The warehouses.</param>
    /// <param name="bins">The bins.</param>
    /// <param name="orders">The sales orders.</param>
    public ReleasePickWaveCommandValidator(IRepository<Warehouse> warehouses, IRepository<WarehouseBin> bins, IRepository<SalesOrder> orders)
    {
        ArgumentNullException.ThrowIfNull(warehouses);
        ArgumentNullException.ThrowIfNull(bins);
        ArgumentNullException.ThrowIfNull(orders);
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "warehouse_id", command.WarehouseId, Presence.Required);
            _ = ContractRules.Filled(failures, "staging_bin_id", command.StagingBinId, Presence.Required);
            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, 2000);

            var ids = command.SalesOrderIds.Value;
            if (ids is not { Count: > 0 })
            {
                ContractRules.Add(failures, "sales_order_ids", "The sales order ids field is required.");
            }
            else if (ids.Count > MaxOrders)
            {
                ContractRules.Add(failures, "sales_order_ids", "The sales order ids field must not have more than 200 items.");
            }
            else
            {
                for (var index = 0; index < ids.Count; index++)
                {
                    var position = index.ToString(CultureInfo.InvariantCulture);
                    if (!Guid.TryParse(ids[index], out _))
                    {
                        ContractRules.Add(failures, "sales_order_ids." + position, "The sales order ids." + position + " field must be a valid UUID.");
                    }
                    else if (ids.Take(index).Any(previous => string.Equals(previous, ids[index], StringComparison.OrdinalIgnoreCase)))
                    {
                        ContractRules.Add(failures, "sales_order_ids." + position, "The sales order ids." + position + " field has a duplicate value.");
                    }
                }
            }
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.WarehouseId.Value is { } warehouse && !await warehouses.AnyAsync(w => w.Id == warehouse, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "warehouse_id", "The selected warehouse id is invalid.");
            }

            if (command.StagingBinId.Value is { } bin && !await bins.AnyAsync(b => b.Id == bin, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "staging_bin_id", "The selected staging bin id is invalid.");
            }

            var keys = (command.SalesOrderIds.Value ?? []).Select(raw => Guid.TryParse(raw, out var id) ? id : Guid.Empty).ToList();
            var wanted = keys.Where(k => k != Guid.Empty).ToArray();
            var found = wanted.Length == 0 ? [] : (await orders.ListAsync(o => wanted.Contains(o.Id), cancellationToken).ConfigureAwait(false)).Select(o => o.Id).ToHashSet();
            for (var index = 0; index < keys.Count; index++)
            {
                if (keys[index] != Guid.Empty && !found.Contains(keys[index]))
                {
                    var position = index.ToString(CultureInfo.InvariantCulture);
                    ContractRules.Add(failures, "sales_order_ids." + position, "The selected sales order ids." + position + " is invalid.");
                }
            }
        });
    }
}
