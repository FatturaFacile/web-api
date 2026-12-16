// <copyright file="LocationRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;

namespace FatturaFacile.Application.AssetManagement.Locations;

/// <summary>The rules of an asset location (Laravel "StoreAssetLocationRequest" and "AssetCatalogController").</summary>
public static class LocationRules
{
    /// <summary>Checks the fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="presence">Whether the code and the name must be sent (creation) or only filled when sent (change).</param>
    public static void Check(ICollection<ValidationFailure> failures, LocationFields body, Presence presence)
    {
        ArgumentNullException.ThrowIfNull(body);
        ContractRules.Text(failures, "code", body.Code, presence, 60);
        ContractRules.Text(failures, "name", body.Name, presence, 150);
        ContractRules.OneOf(failures, "location_type", body.LocationType, Presence.Optional, AssetLookups.LocationTypes);
        ContractRules.Text(failures, "address", body.Address, Presence.Optional, 255);
        ContractRules.Text(failures, "city", body.City, Presence.Optional, 100);
        AssetRules.Size(failures, "country", body.Country, 2);
    }

    /// <summary>Checks the code, the parent and the warehouse against the records of the company.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="self">The location being changed, or <see cref="Guid.Empty"/>.</param>
    /// <param name="locations">The locations.</param>
    /// <param name="warehouses">The warehouses.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the lookups are done.</returns>
    public static Task CheckLookupsAsync(ICollection<ValidationFailure> failures, LocationFields body, Guid self, IRepository<AssetLocation> locations, IRepository<Warehouse> warehouses, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        ArgumentNullException.ThrowIfNull(locations);
        ArgumentNullException.ThrowIfNull(warehouses);
        return CheckLookupsCoreAsync(failures, body, self, locations, warehouses, cancellationToken);
    }

    /// <summary>Copies the fields sent to a location; a field left out keeps its value (or the default of a new location).</summary>
    /// <param name="location">The location.</param>
    /// <param name="body">The fields.</param>
    public static void Apply(AssetLocation location, LocationFields body)
    {
        ArgumentNullException.ThrowIfNull(location);
        ArgumentNullException.ThrowIfNull(body);
        location.Code = body.Code.Value ?? location.Code;
        location.Name = body.Name.Value ?? location.Name;
        location.LocationType = body.LocationType.Value ?? location.LocationType;
        location.Country = body.Country.Value ?? location.Country;
        location.IsActive = body.IsActive.Value ?? location.IsActive;
        location.ParentId = body.ParentId.Or(location.ParentId);
        location.WarehouseId = body.WarehouseId.Or(location.WarehouseId);
        location.Address = body.Address.Or(location.Address);
        location.City = body.City.Or(location.City);
    }

    private static async Task CheckLookupsCoreAsync(ICollection<ValidationFailure> failures, LocationFields body, Guid self, IRepository<AssetLocation> locations, IRepository<Warehouse> warehouses, CancellationToken cancellationToken)
    {
        if (body.Code.Value is { Length: > 0 and <= 60 } code && await locations.AnyAsync(l => l.Code == code && l.Id != self, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "code", "The code has already been taken.");
        }

        if (body.ParentId.Value is { } parent && parent != self && !await locations.AnyAsync(l => l.Id == parent, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "parent_id", "The selected parent id is invalid.");
        }

        if (body.WarehouseId.Value is { } warehouse && !await warehouses.AnyAsync(w => w.Id == warehouse, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "warehouse_id", "The selected warehouse id is invalid.");
        }
    }
}
