// <copyright file="ParsedAddress.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PickingWaveRules;

/// <summary>
/// The destination read from a shipping address.
/// </summary>
/// <param name="Country">The ISO country code (upper case).</param>
/// <param name="PostalCode">The postal code.</param>
/// <param name="Zone">The shipping zone.</param>
public sealed record ParsedAddress(string? Country, string? PostalCode, string? Zone)
{
    /// <summary>Gets an address with nothing found.</summary>
    public static ParsedAddress Empty { get; } = new(Country: null, PostalCode: null, Zone: null);
}
