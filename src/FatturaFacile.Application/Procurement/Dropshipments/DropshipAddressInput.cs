// <copyright file="DropshipAddressInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Dropshipments;

/// <summary>
/// The delivery address of a dropshipment as the request gave it.
/// </summary>
public sealed record DropshipAddressInput
{
    /// <summary>
    /// Gets the recipient name; the name of the customer of the sales order when empty.
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// Gets the street.
    /// </summary>
    public string? Street { get; init; }

    /// <summary>
    /// Gets the house number.
    /// </summary>
    public string? HouseNumber { get; init; }

    /// <summary>
    /// Gets the postal code.
    /// </summary>
    public string? PostalCode { get; init; }

    /// <summary>
    /// Gets the city.
    /// </summary>
    public string? City { get; init; }

    /// <summary>
    /// Gets the region.
    /// </summary>
    public string? Region { get; init; }

    /// <summary>
    /// Gets the ISO country code (two letters).
    /// </summary>
    public string? CountryCode { get; init; }

    /// <summary>
    /// Gets the phone.
    /// </summary>
    public string? Phone { get; init; }

    /// <summary>
    /// Gets the e-mail address.
    /// </summary>
    public string? Email { get; init; }

    /// <summary>
    /// Gets the delivery notes.
    /// </summary>
    public string? DeliveryNotes { get; init; }
}
