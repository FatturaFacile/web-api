// <copyright file="SupplierAddressView.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>An address of a supplier.</summary>
/// <param name="Id">The address.</param>
/// <param name="AddressType">The type.</param>
/// <param name="Street">The street.</param>
/// <param name="PostalCode">The postal code.</param>
/// <param name="City">The city.</param>
/// <param name="Province">The province.</param>
/// <param name="CountryCode">The country.</param>
/// <param name="IsPrimary">Whether it is the main one.</param>
public sealed record SupplierAddressView(Guid Id, string AddressType, string Street, string PostalCode, string City, string? Province, string CountryCode, bool IsPrimary);
