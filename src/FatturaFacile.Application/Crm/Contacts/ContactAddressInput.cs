// <copyright file="ContactAddressInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Contacts;

/// <summary>
/// The "address" object accepted when a contact is saved: it creates or updates the default billing address.
/// </summary>
/// <param name="Street">The street.</param>
/// <param name="HouseNumber">The house number.</param>
/// <param name="PostalCode">The postal code.</param>
/// <param name="City">The city.</param>
/// <param name="StateCanton">The state or canton.</param>
/// <param name="Country">The ISO 3166-1 alpha-2 country code.</param>
public sealed record ContactAddressInput(
    string? Street,
    string? HouseNumber,
    string? PostalCode,
    string? City,
    string? StateCanton,
    string? Country)
{
    /// <summary>
    /// Gets a value indicating whether no field was supplied (an empty object is ignored, like an empty array in Laravel).
    /// </summary>
    public bool IsEmpty => new[] { Street, HouseNumber, PostalCode, City, StateCanton, Country }.All(part => part is null);
}
