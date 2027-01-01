// <copyright file="ProfileAddressInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>An address of the master data form.</summary>
public sealed record ProfileAddressInput
{
    /// <summary>Gets the address type.</summary>
    public string? AddressType { get; init; }

    /// <summary>Gets the street.</summary>
    public string? Street { get; init; }

    /// <summary>Gets the postal code.</summary>
    public string? PostalCode { get; init; }

    /// <summary>Gets the city.</summary>
    public string? City { get; init; }

    /// <summary>Gets the province.</summary>
    public string? Province { get; init; }

    /// <summary>Gets the country.</summary>
    public string? CountryCode { get; init; }

    /// <summary>Gets a value indicating whether this is the main address.</summary>
    public bool IsPrimary { get; init; }
}
