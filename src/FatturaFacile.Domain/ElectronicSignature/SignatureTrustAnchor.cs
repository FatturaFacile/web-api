// <copyright file="SignatureTrustAnchor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ElectronicSignature;

/// <summary>A certificate of a qualified trust service taken from a trusted list: the validator ends a signer chain at one of these.</summary>
public sealed class SignatureTrustAnchor : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the list the certificate comes from, see <see cref="SignatureTrustSources"/>.</summary>
    public string Source { get; set; } = SignatureTrustSources.Eu;

    /// <summary>Gets or sets the SHA-256 thumbprint of the certificate, in lowercase hexadecimal.</summary>
    public string Thumbprint { get; set; } = string.Empty;

    /// <summary>Gets or sets the subject of the certificate.</summary>
    public string Subject { get; set; } = string.Empty;

    /// <summary>Gets or sets the kind of trust service the list gives the certificate (for example a qualified certification authority).</summary>
    public string? ServiceType { get; set; }

    /// <summary>Gets or sets the name of the trust service provider.</summary>
    public string? ProviderName { get; set; }

    /// <summary>Gets or sets the certificate, DER encoded and written in base 64.</summary>
    public string CertificateBase64 { get; set; } = string.Empty;

    /// <summary>Gets or sets when the certificate becomes valid.</summary>
    public DateTime? NotBefore { get; set; }

    /// <summary>Gets or sets when the certificate expires.</summary>
    public DateTime? NotAfter { get; set; }

    /// <summary>Gets or sets when the list was last read.</summary>
    public DateTime SyncedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
