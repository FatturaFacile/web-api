// <copyright file="CustomsDossierDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Customs;

/// <summary>A file attached to a dossier ("customs_dossier_documents").</summary>
public sealed class CustomsDossierDocument : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the dossier.</summary>
    public Guid DossierId { get; set; }

    /// <summary>Gets or sets the kind: invoice, delivery_note, loading_list, email or other.</summary>
    public string DocumentKind { get; set; } = "other";

    /// <summary>Gets or sets the original file name.</summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>Gets or sets the relative storage path.</summary>
    public string StoragePath { get; set; } = string.Empty;

    /// <summary>Gets or sets the SHA-256 of the file, in hexadecimal.</summary>
    public string Sha256 { get; set; } = string.Empty;

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
