// <copyright file="WarrantyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Returns.Warranties;

/// <summary>
/// A warranty of the registry with its validity today (Laravel "WarrantyResource").
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="ProductId">The product.</param>
/// <param name="ProductName">The name of the product.</param>
/// <param name="ProductSku">The SKU of the product.</param>
/// <param name="ContactId">The customer.</param>
/// <param name="CustomerName">The name of the customer.</param>
/// <param name="InvoiceId">The invoice the unit was sold with.</param>
/// <param name="SerialNumber">The serial number of the unit.</param>
/// <param name="LotNumber">The lot number of the batch.</param>
/// <param name="StartsOn">The first day of the warranty.</param>
/// <param name="EndsOn">The last day of the warranty.</param>
/// <param name="CoverageType">What the warranty covers.</param>
/// <param name="CoverageTerms">The terms of the coverage.</param>
/// <param name="Status">The status.</param>
/// <param name="VoidReason">Why the warranty was voided.</param>
/// <param name="Validity">Whether the warranty covers today.</param>
/// <param name="CreatedAt">When the warranty was registered.</param>
/// <param name="UpdatedAt">When the warranty last changed.</param>
public sealed record WarrantyDto(
    Guid Id,
    Guid ProductId,
    string? ProductName,
    string? ProductSku,
    Guid ContactId,
    string? CustomerName,
    Guid? InvoiceId,
    string? SerialNumber,
    string? LotNumber,
    DateOnly StartsOn,
    DateOnly EndsOn,
    string CoverageType,
    string? CoverageTerms,
    string Status,
    string? VoidReason,
    WarrantyValidityDto Validity,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
