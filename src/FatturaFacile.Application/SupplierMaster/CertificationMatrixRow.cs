// <copyright file="CertificationMatrixRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>A row of the validity matrix of a supplier.</summary>
/// <param name="DocumentType">The type.</param>
/// <param name="Required">Whether the country requires it.</param>
/// <param name="DocumentId">The document, or <see langword="null"/> when missing.</param>
/// <param name="State">missing, valid, expiring_soon, expired or pending_verification.</param>
/// <param name="CertificateNumber">The number.</param>
/// <param name="ExpiresAt">The expiry day.</param>
/// <param name="DaysLeft">The days until the expiry.</param>
/// <param name="IsBlocking">Whether an invalid copy blocks.</param>
/// <param name="VerificationStatus">The verification status.</param>
public sealed record CertificationMatrixRow(
    string DocumentType,
    bool Required,
    Guid? DocumentId,
    string State,
    string? CertificateNumber,
    DateOnly? ExpiresAt,
    int? DaysLeft,
    bool IsBlocking,
    string? VerificationStatus);
