// <copyright file="ExpenseReceipt.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ExpenseManagement;

/// <summary>A receipt uploaded with an expense, with the text read from it.</summary>
public sealed class ExpenseReceipt : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the document of the receipt in the document archive.</summary>
    public Guid? DocumentId { get; set; }

    /// <summary>Gets or sets the SHA-256 of the file.</summary>
    public string Sha256 { get; set; } = string.Empty;

    /// <summary>Gets or sets the storage disk.</summary>
    public string Disk { get; set; } = "local";

    /// <summary>Gets or sets the path in the storage.</summary>
    public string Path { get; set; } = string.Empty;

    /// <summary>Gets or sets the name of the uploaded file.</summary>
    public string OriginalName { get; set; } = string.Empty;

    /// <summary>Gets or sets the media type.</summary>
    public string MimeType { get; set; } = string.Empty;

    /// <summary>Gets or sets the size in bytes.</summary>
    public int SizeBytes { get; set; }

    /// <summary>Gets or sets the engine that read the receipt.</summary>
    public string? OcrProvider { get; set; }

    /// <summary>Gets or sets how sure the engine is of what it read (0 to 1).</summary>
    public decimal? OcrConfidence { get; set; }

    /// <summary>Gets or sets the text and fields read, as JSON.</summary>
    public string? OcrPayloadJson { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
