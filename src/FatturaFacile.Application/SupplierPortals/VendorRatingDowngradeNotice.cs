// <copyright file="VendorRatingDowngradeNotice.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Tells the buyers that a supplier dropped to tier C or BLOCKED.</summary>
/// <param name="Email">The buyer.</param>
/// <param name="Name">The buyer name.</param>
/// <param name="SupplierName">The supplier.</param>
/// <param name="SupplierId">The supplier identifier.</param>
/// <param name="PreviousTier">The tier before.</param>
/// <param name="Tier">The new tier.</param>
/// <param name="Score">The score.</param>
/// <param name="Locale">The buyer language.</param>
public sealed record VendorRatingDowngradeNotice(string Email, string Name, string SupplierName, Guid SupplierId, string? PreviousTier, string Tier, string? Score, string? Locale);
