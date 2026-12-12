// <copyright file="ParsedAddress.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Pallets;

/// <summary>
/// The parts of a shipping address that group pallets.
/// </summary>
/// <param name="Country">The country code.</param>
/// <param name="PostalCode">The postal code.</param>
public sealed record ParsedAddress(string? Country, string? PostalCode);
