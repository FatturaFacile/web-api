// <copyright file="PalletDestination.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The destination and carrier a consolidated pallet serves.
/// </summary>
/// <param name="Key">The grouping key.</param>
/// <param name="Country">The country code.</param>
/// <param name="PostalCode">The postal code.</param>
/// <param name="Carrier">The carrier named by the orders.</param>
public sealed record PalletDestination(string Key, string? Country, string? PostalCode, string? Carrier);
