// <copyright file="RegisteredAddressDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MasterData;

/// <summary>The registered office certified by a registry.</summary>
/// <param name="Street">Street.</param>
/// <param name="HouseNumber">House number.</param>
/// <param name="PostalCode">Postal code.</param>
/// <param name="City">City.</param>
/// <param name="Region">Province or canton.</param>
/// <param name="CountryIso">Country.</param>
public sealed record RegisteredAddressDto(string? Street, string? HouseNumber, string? PostalCode, string? City, string? Region, string? CountryIso);
