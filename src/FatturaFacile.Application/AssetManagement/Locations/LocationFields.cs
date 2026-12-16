// <copyright file="LocationFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Locations;

/// <summary>The fields shared by the creation and the change of an asset location (Laravel "StoreAssetLocationRequest").</summary>
public abstract record LocationFields
{
    /// <summary>Gets the code (up to 60 characters, unique per company).</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name (up to 150 characters).</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the parent location.</summary>
    public Optional<Guid?> ParentId { get; init; }

    /// <summary>Gets the linked warehouse.</summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>Gets the location type.</summary>
    public Optional<string?> LocationType { get; init; }

    /// <summary>Gets the street address (up to 255 characters).</summary>
    public Optional<string?> Address { get; init; }

    /// <summary>Gets the city (up to 100 characters).</summary>
    public Optional<string?> City { get; init; }

    /// <summary>Gets the country (two letters).</summary>
    public Optional<string?> Country { get; init; }

    /// <summary>Gets a value indicating whether the location can be chosen; true when left out on creation.</summary>
    public Optional<bool?> IsActive { get; init; }
}
