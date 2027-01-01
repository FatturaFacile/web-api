// <copyright file="SupplierCertificationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>A certificate of the vault.</summary>
/// <param name="Id">The certificate.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="DocumentType">The type.</param>
/// <param name="CertificateNumber">The number.</param>
/// <param name="IssuingAuthority">The issuer.</param>
/// <param name="CountryCode">The country.</param>
/// <param name="IssuedAt">The issue day.</param>
/// <param name="ExpiresAt">The expiry day.</param>
/// <param name="DaysLeft">The days until the expiry.</param>
/// <param name="IsMandatory">Whether it is mandatory.</param>
/// <param name="IsBlocking">Whether an invalid copy blocks.</param>
/// <param name="VerificationStatus">The verification status.</param>
/// <param name="VerifiedAt">When it was verified.</param>
/// <param name="AttachmentId">The attachment.</param>
/// <param name="Notes">The notes.</param>
/// <param name="State">valid, expiring_soon, expired or pending_verification.</param>
public sealed record SupplierCertificationDto(
    Guid Id,
    Guid SupplierId,
    string DocumentType,
    string? CertificateNumber,
    string? IssuingAuthority,
    string? CountryCode,
    DateOnly? IssuedAt,
    DateOnly? ExpiresAt,
    int? DaysLeft,
    bool IsMandatory,
    bool IsBlocking,
    string VerificationStatus,
    DateTime? VerifiedAt,
    Guid? AttachmentId,
    string? Notes,
    string State)
{
    /// <summary>Maps a document.</summary>
    /// <param name="d">The document.</param>
    /// <param name="today">Today.</param>
    /// <returns>The view.</returns>
    public static SupplierCertificationDto From(SupplierDocument d, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(d);
        return new SupplierCertificationDto(
            d.Id,
            d.SupplierId,
            d.DocumentType,
            d.Reference,
            d.IssuingAuthority,
            d.CountryCode,
            d.IssuedAt,
            d.ExpiresAt,
            CertificationRules.DaysLeft(d.ExpiresAt, today),
            d.IsMandatory,
            d.IsBlocking,
            d.VerificationStatus,
            d.VerifiedAt,
            d.AttachmentId,
            d.Notes,
            CertificationRules.State(d, today));
    }
}
