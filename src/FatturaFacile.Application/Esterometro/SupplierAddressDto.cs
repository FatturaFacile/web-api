// <copyright file="SupplierAddressDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Esterometro;

/// <summary>The address of the supplier of a self-invoice.</summary>
/// <param name="Street">The street and number.</param>
/// <param name="PostalCode">The postal code.</param>
/// <param name="City">The city.</param>
/// <param name="Province">The province.</param>
public sealed record SupplierAddressDto(string? Street, string? PostalCode, string? City, string? Province);
