// <copyright file="SupplierProfileView.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The master data of a supplier.</summary>
/// <param name="SupplierId">The supplier.</param>
/// <param name="SupplierCode">The code.</param>
/// <param name="CompanyName">The name.</param>
/// <param name="Currency">The currency.</param>
/// <param name="PaymentTermsCode">The payment terms.</param>
/// <param name="Incoterms">The incoterm.</param>
/// <param name="VatNumber">The VAT number.</param>
/// <param name="FiscalCode">The fiscal code.</param>
/// <param name="QualificationStatus">The procurement status.</param>
/// <param name="MasterStatus">The form status.</param>
/// <param name="QualificationReviewDate">The review day.</param>
/// <param name="RatingScore">The score.</param>
/// <param name="RatingTier">The tier.</param>
/// <param name="Profile">The profile.</param>
/// <param name="Addresses">The addresses.</param>
/// <param name="Contacts">The contacts.</param>
public sealed record SupplierProfileView(
    Guid SupplierId,
    string SupplierCode,
    string CompanyName,
    string Currency,
    string? PaymentTermsCode,
    string? Incoterms,
    string? VatNumber,
    string? FiscalCode,
    string QualificationStatus,
    string MasterStatus,
    DateOnly? QualificationReviewDate,
    decimal? RatingScore,
    string? RatingTier,
    SupplierProfileDetails? Profile,
    IReadOnlyList<SupplierAddressView> Addresses,
    IReadOnlyList<SupplierContactView> Contacts);
