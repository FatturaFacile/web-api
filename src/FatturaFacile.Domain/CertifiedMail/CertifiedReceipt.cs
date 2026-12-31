// <copyright file="CertifiedReceipt.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CertifiedMail;

/// <summary>
/// A legal proof receipt of a certified message ("certified_receipts").
/// </summary>
public sealed class CertifiedReceipt : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the message.</summary>
    public Guid MessageId { get; set; }

    /// <summary>Gets or sets the receipt type.</summary>
    public string ReceiptType { get; set; } = string.Empty;

    /// <summary>Gets or sets the provider type.</summary>
    public string ProviderType { get; set; } = CertifiedMailVocabulary.PecIt;

    /// <summary>Gets or sets the issue instant.</summary>
    public DateTime? IssuedAt { get; set; }

    /// <summary>Gets or sets the provider identifier.</summary>
    public string? Identifier { get; set; }

    /// <summary>Gets or sets the Message-ID of the receipt.</summary>
    public string? ReceiptMessageId { get; set; }

    /// <summary>Gets or sets the error code.</summary>
    public string? ErrorCode { get; set; }

    /// <summary>Gets or sets the delivery mode.</summary>
    public string? DeliveryMode { get; set; }

    /// <summary>Gets or sets the issuer.</summary>
    public string? Issuer { get; set; }

    /// <summary>Gets or sets the platform proof token.</summary>
    public string? ProofToken { get; set; }

    /// <summary>Gets or sets the daticert content as JSON.</summary>
    public string? Daticert { get; set; }

    /// <summary>Gets or sets the stored receipt.</summary>
    public string? RawPath { get; set; }

    /// <summary>Gets or sets the checksum of the receipt.</summary>
    public string? RawSha256 { get; set; }

    /// <summary>Gets or sets the signature verdict.</summary>
    public string SignatureStatus { get; set; } = CertifiedMailVocabulary.SignatureMissing;

    /// <summary>Gets or sets the signature details as JSON.</summary>
    public string? SignatureDetails { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
