// <copyright file="PalletCriteriaRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Wms;
using FluentValidation.Results;

namespace FatturaFacile.Application.Wms.Pallets;

/// <summary>
/// Validates the criteria of a plan or build.
/// </summary>
/// <param name="warehouses">The warehouses.</param>
/// <param name="orders">The sales orders.</param>
public sealed class PalletCriteriaRules(IRepository<Warehouse> warehouses, IRepository<SalesOrder> orders)
{
    /// <summary>The grouping by address.</summary>
    public const string GroupByAddress = "address";

    /// <summary>Gets the groupings.</summary>
    public static IReadOnlyList<string> Groupings { get; } = ["postal_code", GroupByAddress];

    /// <summary>Gets the pallet types with a standard footprint.</summary>
    public static IReadOnlyList<string> PalletTypes { get; } = [WmsContainerTypes.EuroPallet, WmsContainerTypes.IndustrialPallet, WmsContainerTypes.RollCage];

    /// <summary>Checks the values.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="criteria">The criteria.</param>
    public static void Check(ICollection<ValidationFailure> failures, PalletCriteria criteria)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(criteria);
        _ = ContractRules.Filled(failures, "warehouse_id", criteria.WarehouseId, Presence.Required);
        if (criteria.SalesOrderIds.Value is { } ids && (ids.Count > 500 || ids.Any(i => !Guid.TryParse(i, out _)) || ids.Distinct(StringComparer.OrdinalIgnoreCase).Take(ids.Count + 1).Count() != ids.Count))
        {
            ContractRules.Add(failures, "sales_order_ids", "The sales order ids field must list at most 500 distinct UUIDs.");
        }

        if (criteria.DestinationKeys.Value is { } keys && (keys.Count > 200 || keys.Any(k => k.Length > PalletBuild.DestinationKeyMaxLength)))
        {
            ContractRules.Add(failures, "destination_keys", "The destination keys field must list at most 200 keys of 190 characters.");
        }

        ContractRules.Text(failures, "carrier", criteria.Carrier, Presence.Optional, 120);
        ContractRules.OneOf(failures, "group_by", criteria.GroupBy, Presence.Optional, Groupings);
        ContractRules.OneOf(failures, "container_type", criteria.ContainerType, Presence.Optional, PalletTypes);
        ContractRules.Amount(failures, "max_weight_kg", criteria.MaxWeightKg, Presence.Optional, min: 0m, max: 100_000m, minExclusive: true);
        ContractRules.Amount(failures, "max_height_cm", criteria.MaxHeightCm, Presence.Optional, min: 0m, max: 1000m, minExclusive: true);
    }

    /// <summary>Checks that the referenced records exist.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="criteria">The criteria.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task CheckReferencesAsync(ICollection<ValidationFailure> failures, PalletCriteria criteria, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(criteria);
        return CheckReferencesCoreAsync(failures, criteria, cancellationToken);
    }

    private async Task CheckReferencesCoreAsync(ICollection<ValidationFailure> failures, PalletCriteria criteria, CancellationToken cancellationToken)
    {
        if (criteria.WarehouseId.Value is { } warehouse && !await warehouses.AnyAsync(w => w.Id == warehouse, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "warehouse_id", "The selected warehouse id is invalid.");
        }

        var ids = criteria.SalesOrderIds.Value?.Select(i => Guid.TryParse(i, out var id) ? id : Guid.Empty).Distinct().ToList();
        if (ids is { Count: > 0 and <= 500 } && await orders.CountAsync(o => ids.Contains(o.Id), cancellationToken).ConfigureAwait(false) != ids.Count)
        {
            ContractRules.Add(failures, "sales_order_ids", "The selected sales order ids are invalid.");
        }
    }
}
