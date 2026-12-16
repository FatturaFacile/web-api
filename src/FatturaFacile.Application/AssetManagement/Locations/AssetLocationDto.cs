// <copyright file="AssetLocationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Locations;

/// <summary>A physical location of assets (Laravel "AssetLocationResource").</summary>
public sealed record AssetLocationDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the parent location.</summary>
    public Guid? ParentId { get; init; }

    /// <summary>Gets the linked warehouse.</summary>
    public Guid? WarehouseId { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the location type.</summary>
    public string LocationType { get; init; } = string.Empty;

    /// <summary>Gets the street address.</summary>
    public string? Address { get; init; }

    /// <summary>Gets the city.</summary>
    public string? City { get; init; }

    /// <summary>Gets the country.</summary>
    public string Country { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the location can be chosen.</summary>
    public bool IsActive { get; init; }
}
