// <copyright file="RegistryRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>A row of the supplier registry.</summary>
/// <param name="Id">The supplier.</param>
/// <param name="SupplierCode">The code.</param>
/// <param name="CompanyName">The name.</param>
/// <param name="TradeName">The trade name.</param>
/// <param name="CountryCode">The country.</param>
/// <param name="SupplierType">The type.</param>
/// <param name="Currency">The currency.</param>
/// <param name="VatNumber">The VAT number.</param>
/// <param name="UidNumber">The UID.</param>
/// <param name="PartitaIva">The partita IVA.</param>
/// <param name="CodiceFiscale">The codice fiscale.</param>
/// <param name="Iban">The IBAN.</param>
/// <param name="IsQrIban">Whether it is a QR-IBAN.</param>
/// <param name="QualificationStatus">The procurement status.</param>
/// <param name="MasterStatus">The form status.</param>
/// <param name="RatingScore">The score.</param>
/// <param name="RatingTier">The tier.</param>
/// <param name="ExpiredCertifications">The expired certificates.</param>
/// <param name="ExpiringCertifications">The certificates expiring soon.</param>
/// <param name="PoBlocked">Whether order issue is blocked.</param>
/// <param name="PoBlockReasons">The reasons.</param>
public sealed record RegistryRow(
    Guid Id,
    string SupplierCode,
    string CompanyName,
    string? TradeName,
    string CountryCode,
    string? SupplierType,
    string Currency,
    string? VatNumber,
    string? UidNumber,
    string? PartitaIva,
    string? CodiceFiscale,
    string? Iban,
    bool IsQrIban,
    string QualificationStatus,
    string MasterStatus,
    decimal? RatingScore,
    string? RatingTier,
    int ExpiredCertifications,
    int ExpiringCertifications,
    bool PoBlocked,
    IReadOnlyList<string> PoBlockReasons);
