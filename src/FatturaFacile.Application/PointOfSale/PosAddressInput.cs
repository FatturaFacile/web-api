// <copyright file="PosAddressInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>The billing address typed at the counter.</summary>
/// <param name="Street">The street.</param>
/// <param name="HouseNumber">The house number.</param>
/// <param name="PostalCode">The postal code.</param>
/// <param name="City">The city.</param>
/// <param name="StateCanton">The province or canton.</param>
/// <param name="Country">The country; the customer's when omitted.</param>
public sealed record PosAddressInput(string? Street, string? HouseNumber, string? PostalCode, string? City, string? StateCanton, string? Country);
