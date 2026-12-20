// <copyright file="PreservationRecord.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DocumentTrust;

/// <summary>The proof that a document was handed to a preservation provider with the hash of its content.</summary>
public sealed class PreservationRecord : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the document that was preserved.</summary>
    public Guid DocumentId { get; set; }

    /// <summary>Gets or sets the kind of document, one of <see cref="PreservationDocumentClasses"/> or the source it came from.</summary>
    public string DocumentType { get; set; } = string.Empty;

    /// <summary>Gets or sets who keeps the document.</summary>
    public string Provider { get; set; } = string.Empty;

    /// <summary>Gets or sets the state of the preservation.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Gets or sets the reference given by the provider.</summary>
    public string? Reference { get; set; }

    /// <summary>Gets or sets the SHA-256 of the content that was preserved.</summary>
    public string ContentSha256 { get; set; } = string.Empty;

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
