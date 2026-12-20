// <copyright file="DocumentSignature.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DocumentTrust;

/// <summary>The signature of the content of a document.</summary>
public sealed class DocumentSignature : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the kind of document that was signed.</summary>
    public string DocumentType { get; set; } = string.Empty;

    /// <summary>Gets or sets the document that was signed.</summary>
    public Guid DocumentId { get; set; }

    /// <summary>Gets or sets the driver that signed, one of <see cref="SigningDrivers"/>.</summary>
    public string Driver { get; set; } = string.Empty;

    /// <summary>Gets or sets the format of the signature, one of <see cref="SigningFormats"/>.</summary>
    public string Format { get; set; } = string.Empty;

    /// <summary>Gets or sets the SHA-256 of the signed content.</summary>
    public string ContentSha256 { get; set; } = string.Empty;

    /// <summary>Gets or sets the signature, as text.</summary>
    public string Signature { get; set; } = string.Empty;

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
