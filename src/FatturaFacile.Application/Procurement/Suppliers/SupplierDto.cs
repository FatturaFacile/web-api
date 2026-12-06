// <copyright file="SupplierDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// A supplier as the API returns it (Laravel "SupplierResource").
/// </summary>
/// <param name="Id">The supplier (the same identifier as its contact).</param>
/// <param name="SupplierCode">The supplier code.</param>
/// <param name="CompanyName">The company name.</param>
/// <param name="VatNumber">The VAT number.</param>
/// <param name="FiscalCode">The fiscal code.</param>
/// <param name="Status">The record status.</param>
/// <param name="IsApprovedVendor">Whether the supplier is on the approved vendor list.</param>
/// <param name="Rating">The rating letter.</param>
/// <param name="CreditLimit">The credit limit.</param>
/// <param name="Currency">The currency.</param>
/// <param name="PaymentTermsCode">The payment terms code.</param>
/// <param name="Incoterms">The incoterm.</param>
/// <param name="IsLocked">Whether a workflow locked the supplier.</param>
/// <param name="ContactId">The contact of the supplier.</param>
/// <param name="QualificationStatus">The qualification status.</param>
/// <param name="QualifiedAt">The day the supplier was qualified.</param>
/// <param name="QualificationReviewDate">The day the qualification has to be reviewed.</param>
/// <param name="OverReceiptTolerancePercent">The over-receipt tolerance of the supplier, with two decimals.</param>
/// <param name="PriceTolerancePercent">The invoice price tolerance of the supplier, with two decimals.</param>
/// <param name="Category">The category, or <see langword="null"/>.</param>
/// <param name="CreatedAt">The moment the supplier was registered.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A flat response contract that mirrors the Laravel resource field by field.")]
public sealed record SupplierDto(
    Guid Id,
    string SupplierCode,
    string CompanyName,
    string? VatNumber,
    string? FiscalCode,
    string Status,
    bool IsApprovedVendor,
    string Rating,
    decimal CreditLimit,
    string Currency,
    string? PaymentTermsCode,
    string? Incoterms,
    bool IsLocked,
    Guid? ContactId,
    string QualificationStatus,
    DateOnly? QualifiedAt,
    DateOnly? QualificationReviewDate,
    string? OverReceiptTolerancePercent,
    string? PriceTolerancePercent,
    SupplierCategoryDto? Category,
    DateTime? CreatedAt);
